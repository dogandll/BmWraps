using BMWraps.Business.Abstract;
using BMWraps.Business.DTOs;
using BMWraps.DataAccess.Context;
using BMWraps.Entities.Concrete;
using Microsoft.EntityFrameworkCore;

namespace BMWraps.Business.Concrete;

public class CatalogService : ICatalogService
{
    private readonly BmWrapsDbContext _db;

    public CatalogService(BmWrapsDbContext db) => _db = db;

    public async Task<QuoteWizardCatalogDto> GetWizardCatalogAsync(CancellationToken cancellationToken = default)
    {
        return new QuoteWizardCatalogDto
        {
            VehicleTypes = (await GetVehicleTypesAsync(true, cancellationToken)).ToList(),
            Packages = (await GetPackagesAsync(true, cancellationToken)).ToList(),
            CoatingAreas = (await GetCoatingAreasAsync(true, cancellationToken)).ToList(),
            WindowFilms = (await GetWindowFilmsAsync(true, cancellationToken)).ToList()
        };
    }

    public async Task<IReadOnlyList<CoatingAreaDto>> GetAreasWithPricesAsync(int vehicleTypeId, CancellationToken cancellationToken = default)
    {
        return await _db.VehicleTypeAreaPrices.AsNoTracking()
            .Include(x => x.CoatingArea)
            .Where(x => x.VehicleTypeId == vehicleTypeId && x.IsActive && x.CoatingArea.IsActive)
            .OrderBy(x => x.CoatingArea.DisplayOrder)
            .Select(x => new CoatingAreaDto
            {
                Id = x.CoatingArea.Id,
                Name = x.CoatingArea.Name,
                Code = x.CoatingArea.Code,
                Description = x.CoatingArea.Description,
                IconCssClass = x.CoatingArea.IconCssClass,
                DisplayOrder = x.CoatingArea.DisplayOrder,
                IsActive = x.CoatingArea.IsActive,
                PriceForSelectedVehicle = x.Price
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<VehicleTypeDto>> GetVehicleTypesAsync(bool activeOnly = true, CancellationToken cancellationToken = default)
    {
        var q = _db.VehicleTypes.AsNoTracking().AsQueryable();
        if (activeOnly) q = q.Where(x => x.IsActive);
        return await q.OrderBy(x => x.DisplayOrder).Select(x => new VehicleTypeDto
        {
            Id = x.Id,
            Name = x.Name,
            Description = x.Description,
            IconCssClass = x.IconCssClass,
            ImagePath = x.ImagePath,
            DisplayOrder = x.DisplayOrder,
            IsActive = x.IsActive
        }).ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<PpfPackageDto>> GetPackagesAsync(bool activeOnly = true, CancellationToken cancellationToken = default)
    {
        var q = _db.PpfPackages.AsNoTracking().AsQueryable();
        if (activeOnly) q = q.Where(x => x.IsActive);
        return await q.OrderBy(x => x.DisplayOrder).Select(x => new PpfPackageDto
        {
            Id = x.Id,
            Name = x.Name,
            Brand = x.Brand,
            Description = x.Description,
            WarrantyText = x.WarrantyText,
            BasePrice = x.BasePrice,
            DisplayOrder = x.DisplayOrder,
            IsActive = x.IsActive
        }).ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<CoatingAreaDto>> GetCoatingAreasAsync(bool activeOnly = true, CancellationToken cancellationToken = default)
    {
        var q = _db.CoatingAreas.AsNoTracking().AsQueryable();
        if (activeOnly) q = q.Where(x => x.IsActive);
        return await q.OrderBy(x => x.DisplayOrder).Select(x => new CoatingAreaDto
        {
            Id = x.Id,
            Name = x.Name,
            Code = x.Code,
            Description = x.Description,
            IconCssClass = x.IconCssClass,
            DisplayOrder = x.DisplayOrder,
            IsActive = x.IsActive
        }).ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<WindowFilmOptionDto>> GetWindowFilmsAsync(bool activeOnly = true, CancellationToken cancellationToken = default)
    {
        var q = _db.WindowFilmOptions.AsNoTracking().AsQueryable();
        if (activeOnly) q = q.Where(x => x.IsActive);
        return await q.OrderBy(x => x.DisplayOrder).Select(x => new WindowFilmOptionDto
        {
            Id = x.Id,
            Name = x.Name,
            Brand = x.Brand,
            Description = x.Description,
            Price = x.Price,
            DisplayOrder = x.DisplayOrder,
            IsActive = x.IsActive
        }).ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<AreaPriceDto>> GetAreaPricesAsync(CancellationToken cancellationToken = default)
    {
        return await _db.VehicleTypeAreaPrices.AsNoTracking()
            .Include(x => x.VehicleType)
            .Include(x => x.CoatingArea)
            .OrderBy(x => x.VehicleType.DisplayOrder)
            .ThenBy(x => x.CoatingArea.DisplayOrder)
            .Select(x => new AreaPriceDto
            {
                Id = x.Id,
                VehicleTypeId = x.VehicleTypeId,
                VehicleTypeName = x.VehicleType.Name,
                CoatingAreaId = x.CoatingAreaId,
                CoatingAreaName = x.CoatingArea.Name,
                Price = x.Price,
                IsActive = x.IsActive
            })
            .ToListAsync(cancellationToken);
    }

    public async Task UpdateAreaPriceAsync(int id, decimal price, CancellationToken cancellationToken = default)
    {
        var entity = await _db.VehicleTypeAreaPrices.FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
            ?? throw new InvalidOperationException("Fiyat kaydı bulunamadı.");
        entity.Price = price;
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdatePackagePriceAsync(int id, decimal basePrice, CancellationToken cancellationToken = default)
    {
        var entity = await _db.PpfPackages.FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
            ?? throw new InvalidOperationException("Paket bulunamadı.");
        entity.BasePrice = basePrice;
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateWindowFilmPriceAsync(int id, decimal price, CancellationToken cancellationToken = default)
    {
        var entity = await _db.WindowFilmOptions.FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
            ?? throw new InvalidOperationException("Cam filmi seçeneği bulunamadı.");
        entity.Price = price;
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<(bool Success, string? Error)> CreatePackageAsync(PpfPackageDto dto, CancellationToken cancellationToken = default)
    {
        var error = ValidatePackage(dto);
        if (error is not null) return (false, error);

        _db.PpfPackages.Add(new PpfPackage
        {
            Name = dto.Name.Trim(),
            Brand = NormalizeOptional(dto.Brand),
            Description = NormalizeOptional(dto.Description),
            WarrantyText = NormalizeOptional(dto.WarrantyText),
            BasePrice = dto.BasePrice,
            DisplayOrder = dto.DisplayOrder,
            IsActive = dto.IsActive
        });
        await _db.SaveChangesAsync(cancellationToken);
        return (true, null);
    }

    public async Task<(bool Success, string? Error)> UpdatePackageAsync(PpfPackageDto dto, CancellationToken cancellationToken = default)
    {
        var error = ValidatePackage(dto);
        if (error is not null) return (false, error);

        var entity = await _db.PpfPackages.FirstOrDefaultAsync(x => x.Id == dto.Id, cancellationToken);
        if (entity is null) return (false, "Paket bulunamadı.");

        entity.Name = dto.Name.Trim();
        entity.Brand = NormalizeOptional(dto.Brand);
        entity.Description = NormalizeOptional(dto.Description);
        entity.WarrantyText = NormalizeOptional(dto.WarrantyText);
        entity.BasePrice = dto.BasePrice;
        entity.DisplayOrder = dto.DisplayOrder;
        entity.IsActive = dto.IsActive;
        await _db.SaveChangesAsync(cancellationToken);
        return (true, null);
    }

    public async Task<(bool Success, string? Error)> DeletePackageAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await _db.PpfPackages.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (entity is null) return (false, "Paket bulunamadı.");

        _db.PpfPackages.Remove(entity);
        await _db.SaveChangesAsync(cancellationToken);
        return (true, null);
    }

    public async Task<(bool Success, string? Error)> CreateWindowFilmAsync(WindowFilmOptionDto dto, CancellationToken cancellationToken = default)
    {
        var error = ValidateWindowFilm(dto);
        if (error is not null) return (false, error);

        _db.WindowFilmOptions.Add(new WindowFilmOption
        {
            Name = dto.Name.Trim(),
            Brand = NormalizeOptional(dto.Brand),
            Description = NormalizeOptional(dto.Description),
            Price = dto.Price,
            DisplayOrder = dto.DisplayOrder,
            IsActive = dto.IsActive
        });
        await _db.SaveChangesAsync(cancellationToken);
        return (true, null);
    }

    public async Task<(bool Success, string? Error)> UpdateWindowFilmAsync(WindowFilmOptionDto dto, CancellationToken cancellationToken = default)
    {
        var error = ValidateWindowFilm(dto);
        if (error is not null) return (false, error);

        var entity = await _db.WindowFilmOptions.FirstOrDefaultAsync(x => x.Id == dto.Id, cancellationToken);
        if (entity is null) return (false, "Cam filmi seçeneği bulunamadı.");

        entity.Name = dto.Name.Trim();
        entity.Brand = NormalizeOptional(dto.Brand);
        entity.Description = NormalizeOptional(dto.Description);
        entity.Price = dto.Price;
        entity.DisplayOrder = dto.DisplayOrder;
        entity.IsActive = dto.IsActive;
        await _db.SaveChangesAsync(cancellationToken);
        return (true, null);
    }

    public async Task<(bool Success, string? Error)> DeleteWindowFilmAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await _db.WindowFilmOptions.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (entity is null) return (false, "Cam filmi seçeneği bulunamadı.");

        _db.WindowFilmOptions.Remove(entity);
        await _db.SaveChangesAsync(cancellationToken);
        return (true, null);
    }

    private static string? ValidatePackage(PpfPackageDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            return "Paket adı zorunludur.";
        if (dto.Name.Trim().Length > 150)
            return "Paket adı en fazla 150 karakter olabilir.";
        if (dto.Brand?.Trim().Length > 100)
            return "Marka en fazla 100 karakter olabilir.";
        if (dto.Description?.Trim().Length > 1000)
            return "Açıklama en fazla 1000 karakter olabilir.";
        if (dto.WarrantyText?.Trim().Length > 200)
            return "Garanti metni en fazla 200 karakter olabilir.";
        if (dto.BasePrice < 0)
            return "Fiyat negatif olamaz.";
        return null;
    }

    private static string? ValidateWindowFilm(WindowFilmOptionDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            return "Cam filmi adı zorunludur.";
        if (dto.Name.Trim().Length > 150)
            return "Cam filmi adı en fazla 150 karakter olabilir.";
        if (dto.Brand?.Trim().Length > 100)
            return "Marka en fazla 100 karakter olabilir.";
        if (dto.Description?.Trim().Length > 1000)
            return "Açıklama en fazla 1000 karakter olabilir.";
        if (dto.Price < 0)
            return "Fiyat negatif olamaz.";
        return null;
    }

    private static string? NormalizeOptional(string? value)
        => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
