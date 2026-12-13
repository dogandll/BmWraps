using BMWraps.Business.Abstract;
using BMWraps.Business.DTOs;
using BMWraps.DataAccess.Context;
using BMWraps.Entities.Concrete;
using BMWraps.Entities.Enums;
using Microsoft.EntityFrameworkCore;

namespace BMWraps.Business.Concrete;

public class QuoteService : IQuoteService
{
    private readonly BmWrapsDbContext _db;
    private readonly INotificationService _notifications;
    private readonly IScheduleService _schedule;

    public QuoteService(BmWrapsDbContext db, INotificationService notifications, IScheduleService schedule)
    {
        _db = db;
        _notifications = notifications;
        _schedule = schedule;
    }

    public async Task<QuoteCalculateResultDto> CalculateAsync(QuoteCalculateRequestDto request, CancellationToken cancellationToken = default)
    {
        var result = new QuoteCalculateResultDto();

        if (request.VehicleTypeId <= 0 || request.PpfPackageId <= 0)
        {
            result.ErrorMessage = "Araç tipi ve PPF paketi seçilmelidir.";
            return result;
        }

        if (request.CoatingAreaIds is null || request.CoatingAreaIds.Count == 0)
        {
            result.ErrorMessage = "En az bir kaplama alanı seçilmelidir.";
            return result;
        }

        var vehicle = await _db.VehicleTypes.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.VehicleTypeId && x.IsActive, cancellationToken);
        var package = await _db.PpfPackages.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.PpfPackageId && x.IsActive, cancellationToken);

        if (vehicle is null || package is null)
        {
            result.ErrorMessage = "Geçersiz araç tipi veya PPF paketi.";
            return result;
        }

        var distinctAreaIds = request.CoatingAreaIds.Distinct().ToList();
        var prices = await _db.VehicleTypeAreaPrices.AsNoTracking()
            .Include(x => x.CoatingArea)
            .Where(x => x.VehicleTypeId == request.VehicleTypeId
                        && distinctAreaIds.Contains(x.CoatingAreaId)
                        && x.IsActive
                        && x.CoatingArea.IsActive)
            .ToListAsync(cancellationToken);

        if (prices.Count != distinctAreaIds.Count)
        {
            result.ErrorMessage = "Seçilen kaplama alanlarından bazıları için fiyat tanımlı değil.";
            return result;
        }

        WindowFilmOption? windowFilm = null;
        if (request.WindowFilmOptionId is > 0)
        {
            windowFilm = await _db.WindowFilmOptions.AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == request.WindowFilmOptionId && x.IsActive, cancellationToken);
            if (windowFilm is null)
            {
                result.ErrorMessage = "Geçersiz cam filmi seçeneği.";
                return result;
            }
        }

        result.Success = true;
        result.VehicleTypeName = vehicle.Name;
        result.PpfPackageName = package.Name;
        result.PackagePrice = package.BasePrice;
        result.Lines.Add(new QuoteLineDto
        {
            ItemType = QuoteItemType.PpfPackage.ToString(),
            ReferenceId = package.Id,
            Name = package.Name,
            UnitPrice = package.BasePrice,
            LineTotal = package.BasePrice
        });

        decimal areasTotal = 0;
        foreach (var price in prices.OrderBy(x => x.CoatingArea.DisplayOrder))
        {
            areasTotal += price.Price;
            result.Lines.Add(new QuoteLineDto
            {
                ItemType = QuoteItemType.CoatingArea.ToString(),
                ReferenceId = price.CoatingAreaId,
                Name = price.CoatingArea.Name,
                UnitPrice = price.Price,
                LineTotal = price.Price
            });
        }

        result.AreasTotal = areasTotal;

        if (windowFilm is not null && windowFilm.Price > 0)
        {
            result.WindowFilmName = windowFilm.Name;
            result.WindowFilmPrice = windowFilm.Price;
            result.Lines.Add(new QuoteLineDto
            {
                ItemType = QuoteItemType.WindowFilm.ToString(),
                ReferenceId = windowFilm.Id,
                Name = windowFilm.Name,
                UnitPrice = windowFilm.Price,
                LineTotal = windowFilm.Price
            });
        }
        else if (windowFilm is not null)
        {
            result.WindowFilmName = windowFilm.Name;
            result.WindowFilmPrice = 0;
        }

        result.SubTotal = result.PackagePrice + result.AreasTotal + result.WindowFilmPrice;
        result.Total = result.SubTotal;
        result.VatIncluded = true;
        return result;
    }

    public async Task<QuoteCreateResultDto> CreateAsync(QuoteCreateRequestDto request, CancellationToken cancellationToken = default)
    {
        var calc = await CalculateAsync(new QuoteCalculateRequestDto
        {
            VehicleTypeId = request.VehicleTypeId,
            PpfPackageId = request.PpfPackageId,
            CoatingAreaIds = request.CoatingAreaIds,
            WindowFilmOptionId = request.WindowFilmOptionId
        }, cancellationToken);

        if (!calc.Success)
        {
            return new QuoteCreateResultDto { ErrorMessage = calc.ErrorMessage };
        }

        var preferredDate = request.PreferredDate.Date;
        if (!await _schedule.IsSlotAvailableAsync(preferredDate, request.PreferredTimeSlot, cancellationToken))
        {
            return new QuoteCreateResultDto
            {
                ErrorMessage = "Seçilen randevu saati dolu. Lütfen müsait bir tarih/saat seçin."
            };
        }

        var quoteNumber = await GenerateQuoteNumberAsync(cancellationToken);

        var quote = new Quote
        {
            QuoteNumber = quoteNumber,
            CustomerName = request.CustomerName.Trim(),
            CustomerEmail = request.CustomerEmail.Trim(),
            CustomerPhone = request.CustomerPhone.Trim(),
            CustomerNotes = string.IsNullOrWhiteSpace(request.CustomerNotes) ? null : request.CustomerNotes.Trim(),
            VehicleTypeId = request.VehicleTypeId,
            VehicleTypeName = calc.VehicleTypeName!,
            PpfPackageId = request.PpfPackageId,
            PpfPackageName = calc.PpfPackageName!,
            PackagePriceSnapshot = calc.PackagePrice,
            WindowFilmOptionId = request.WindowFilmOptionId > 0 ? request.WindowFilmOptionId : null,
            WindowFilmName = calc.WindowFilmName,
            WindowFilmPriceSnapshot = calc.WindowFilmPrice > 0 ? calc.WindowFilmPrice : null,
            SubTotal = calc.SubTotal,
            Total = calc.Total,
            VatIncluded = true,
            Currency = "TRY",
            Status = QuoteStatus.New,
            PreferredDate = preferredDate,
            PreferredTimeSlot = request.PreferredTimeSlot
        };

        var order = 1;
        foreach (var line in calc.Lines)
        {
            quote.Items.Add(new QuoteItem
            {
                ItemType = Enum.Parse<QuoteItemType>(line.ItemType),
                ReferenceId = line.ReferenceId,
                Name = line.Name,
                UnitPrice = line.UnitPrice,
                Quantity = 1,
                LineTotal = line.LineTotal,
                DisplayOrder = order++
            });
        }

        _db.Quotes.Add(quote);
        await _db.SaveChangesAsync(cancellationToken);

        var book = await _schedule.BookSlotAsync(preferredDate, request.PreferredTimeSlot, quote.Id, cancellationToken);
        if (!book.Success)
        {
            _db.Quotes.Remove(quote);
            await _db.SaveChangesAsync(cancellationToken);
            return new QuoteCreateResultDto { ErrorMessage = book.Error };
        }

        await _notifications.CreateAsync(
            NotificationType.NewQuote,
            "Yeni teklif + randevu",
            $"{quote.CustomerName} - {quote.QuoteNumber} | {preferredDate:dd.MM.yyyy} {request.PreferredTimeSlot} ({quote.Total:N0} TL)",
            nameof(Quote),
            quote.Id,
            cancellationToken);

        return new QuoteCreateResultDto
        {
            Success = true,
            QuoteId = quote.Id,
            QuoteNumber = quote.QuoteNumber,
            Total = quote.Total
        };
    }

    public async Task<IReadOnlyList<QuoteListItemDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _db.Quotes.AsNoTracking()
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => new QuoteListItemDto
            {
                Id = x.Id,
                QuoteNumber = x.QuoteNumber,
                CustomerName = x.CustomerName,
                CustomerEmail = x.CustomerEmail,
                CustomerPhone = x.CustomerPhone,
                VehicleTypeName = x.VehicleTypeName,
                PpfPackageName = x.PpfPackageName,
                Total = x.Total,
                Status = x.Status.ToString(),
                CreatedAt = x.CreatedAt,
                PreferredDate = x.PreferredDate,
                PreferredTimeSlot = x.PreferredTimeSlot
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<QuoteDetailDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var quote = await _db.Quotes.AsNoTracking()
            .Include(x => x.Items)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (quote is null) return null;

        return new QuoteDetailDto
        {
            Id = quote.Id,
            QuoteNumber = quote.QuoteNumber,
            CustomerName = quote.CustomerName,
            CustomerEmail = quote.CustomerEmail,
            CustomerPhone = quote.CustomerPhone,
            CustomerNotes = quote.CustomerNotes,
            AdminNotes = quote.AdminNotes,
            VehicleTypeName = quote.VehicleTypeName,
            PpfPackageName = quote.PpfPackageName,
            WindowFilmName = quote.WindowFilmName,
            PackagePriceSnapshot = quote.PackagePriceSnapshot,
            WindowFilmPriceSnapshot = quote.WindowFilmPriceSnapshot,
            SubTotal = quote.SubTotal,
            Total = quote.Total,
            VatIncluded = quote.VatIncluded,
            Status = quote.Status.ToString(),
            CreatedAt = quote.CreatedAt,
            PreferredDate = quote.PreferredDate,
            PreferredTimeSlot = quote.PreferredTimeSlot,
            Items = quote.Items.OrderBy(i => i.DisplayOrder).Select(i => new QuoteLineDto
            {
                Id = i.Id,
                ItemType = i.ItemType.ToString(),
                ReferenceId = i.ReferenceId,
                Name = i.Name,
                UnitPrice = i.UnitPrice,
                LineTotal = i.LineTotal
            }).ToList()
        };
    }

    public async Task<bool> UpdateStatusAsync(int id, QuoteStatus status, string? adminNotes, CancellationToken cancellationToken = default)
    {
        var quote = await _db.Quotes.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (quote is null) return false;

        quote.Status = status;
        if (adminNotes is not null)
            quote.AdminNotes = adminNotes;

        await _db.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> UpdateItemPricesAsync(int quoteId, IReadOnlyDictionary<int, decimal> itemPrices, CancellationToken cancellationToken = default)
    {
        var quote = await _db.Quotes
            .Include(x => x.Items)
            .FirstOrDefaultAsync(x => x.Id == quoteId, cancellationToken);

        if (quote is null) return false;

        foreach (var item in quote.Items)
        {
            if (!itemPrices.TryGetValue(item.Id, out var newPrice) || newPrice < 0)
                continue;

            item.UnitPrice = newPrice;
            item.LineTotal = newPrice * item.Quantity;

            if (item.ItemType == QuoteItemType.PpfPackage)
                quote.PackagePriceSnapshot = newPrice;
            else if (item.ItemType == QuoteItemType.WindowFilm)
                quote.WindowFilmPriceSnapshot = newPrice;
        }

        quote.SubTotal = quote.Items.Sum(i => i.LineTotal);
        quote.Total = quote.SubTotal;
        await _db.SaveChangesAsync(cancellationToken);
        return true;
    }

    private async Task<string> GenerateQuoteNumberAsync(CancellationToken cancellationToken)
    {
        var datePart = DateTime.UtcNow.ToString("yyyyMMdd");
        var prefix = $"BMW-{datePart}-";
        var count = await _db.Quotes.IgnoreQueryFilters()
            .CountAsync(x => x.QuoteNumber.StartsWith(prefix), cancellationToken);
        return $"{prefix}{(count + 1):D4}";
    }
}
