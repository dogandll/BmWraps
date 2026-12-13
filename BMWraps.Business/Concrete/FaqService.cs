using BMWraps.Business.Abstract;
using BMWraps.Business.DTOs;
using BMWraps.DataAccess.Context;
using BMWraps.Entities.Concrete;
using Microsoft.EntityFrameworkCore;

namespace BMWraps.Business.Concrete;

public class FaqService : IFaqService
{
    private readonly BmWrapsDbContext _db;

    public FaqService(BmWrapsDbContext db) => _db = db;

    public async Task<IReadOnlyList<FaqItemDto>> GetActiveAsync(CancellationToken cancellationToken = default)
    {
        await EnsureSeedAsync(cancellationToken);
        return await _db.FaqItems.AsNoTracking()
            .Where(x => x.IsActive)
            .OrderBy(x => x.DisplayOrder)
            .ThenBy(x => x.Id)
            .Select(Map)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<FaqItemDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        await EnsureSeedAsync(cancellationToken);
        return await _db.FaqItems.AsNoTracking()
            .OrderBy(x => x.DisplayOrder)
            .ThenBy(x => x.Id)
            .Select(Map)
            .ToListAsync(cancellationToken);
    }

    public async Task<FaqItemDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => await _db.FaqItems.AsNoTracking()
            .Where(x => x.Id == id)
            .Select(Map)
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<(bool Success, string? Error)> CreateAsync(FaqItemDto dto, CancellationToken cancellationToken = default)
    {
        await EnsureSeedAsync(cancellationToken);
        var error = Validate(dto);
        if (error is not null) return (false, error);

        var order = dto.DisplayOrder > 0
            ? dto.DisplayOrder
            : (await _db.FaqItems.MaxAsync(x => (int?)x.DisplayOrder, cancellationToken) ?? 0) + 1;

        _db.FaqItems.Add(new FaqItem
        {
            Question = dto.Question.Trim(),
            Answer = dto.Answer.Trim(),
            DisplayOrder = order,
            IsActive = dto.IsActive
        });
        await _db.SaveChangesAsync(cancellationToken);
        return (true, null);
    }

    public async Task<(bool Success, string? Error)> UpdateAsync(FaqItemDto dto, CancellationToken cancellationToken = default)
    {
        var error = Validate(dto);
        if (error is not null) return (false, error);

        var entity = await _db.FaqItems.FirstOrDefaultAsync(x => x.Id == dto.Id, cancellationToken);
        if (entity is null) return (false, "SSS kaydı bulunamadı.");

        entity.Question = dto.Question.Trim();
        entity.Answer = dto.Answer.Trim();
        entity.DisplayOrder = dto.DisplayOrder;
        entity.IsActive = dto.IsActive;
        await _db.SaveChangesAsync(cancellationToken);
        return (true, null);
    }

    public async Task<(bool Success, string? Error)> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await _db.FaqItems.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (entity is null) return (false, "SSS kaydı bulunamadı.");

        entity.IsDeleted = true;
        await _db.SaveChangesAsync(cancellationToken);
        return (true, null);
    }

    public async Task MoveAsync(int id, int direction, CancellationToken cancellationToken = default)
    {
        var items = await _db.FaqItems
            .OrderBy(x => x.DisplayOrder)
            .ThenBy(x => x.Id)
            .ToListAsync(cancellationToken);

        var index = items.FindIndex(x => x.Id == id);
        var target = index + direction;
        if (index < 0 || target < 0 || target >= items.Count)
            return;

        (items[index].DisplayOrder, items[target].DisplayOrder) = (items[target].DisplayOrder, items[index].DisplayOrder);
        if (items[index].DisplayOrder == items[target].DisplayOrder)
        {
            for (var i = 0; i < items.Count; i++)
                items[i].DisplayOrder = i + 1;
            (items[index].DisplayOrder, items[target].DisplayOrder) = (items[target].DisplayOrder, items[index].DisplayOrder);
        }

        await _db.SaveChangesAsync(cancellationToken);
    }

    private async Task EnsureSeedAsync(CancellationToken cancellationToken)
    {
        if (await _db.FaqItems.IgnoreQueryFilters().AnyAsync(cancellationToken))
            return;

        var seeds = new (string Question, string Answer)[]
        {
            ("What is car detailing?", "Car detailing is a thorough cleaning, restoration, and finishing of a vehicle to produce a show-quality cleanliness and polish, both inside and out."),
            ("How often should I get my car detailed?", "It depends on your usage, but most experts recommend detailing every 3–6 months to maintain your car’s appearance and protect its value."),
            ("What’s included in a full detailing service?", "A full detail typically includes exterior wash and polish, interior vacuuming and shampooing, leather conditioning, window cleaning, and engine bay cleaning."),
            ("Will detailing remove scratches and stains?", "Light scratches and stains can often be removed through polishing and deep cleaning. Heavier damage may require paint correction or special treatment."),
            ("How long does a detailing session take?", "Depending on the vehicle size and service level, a full detailing can take between 2 to 6 hours. We’ll let you know the estimated time during booking."),
            ("PPF nedir?", "Paint Protection Film, aracınızın boyasını taş çarpması, çizik ve UV etkisine karşı koruyan şeffaf bir film uygulamasıdır."),
            ("Teklif için üye olmam gerekir mi?", "Hayır. İlk sürümde üye olmadan araç tipi ve kaplama alanlarını seçerek teklif oluşturabilirsiniz."),
            ("Fiyatlar nasıl hesaplanır?", "Fiyatlar sunucu tarafında; seçilen araç tipi, PPF paketi, kaplama bölgeleri ve cam filmi seçeneklerine göre hesaplanır.")
        };

        var order = 1;
        foreach (var seed in seeds)
        {
            _db.FaqItems.Add(new FaqItem
            {
                Question = seed.Question,
                Answer = seed.Answer,
                DisplayOrder = order++,
                IsActive = true
            });
        }

        await _db.SaveChangesAsync(cancellationToken);
    }

    private static string? Validate(FaqItemDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Question))
            return "Soru zorunludur.";
        if (dto.Question.Trim().Length > 500)
            return "Soru en fazla 500 karakter olabilir.";
        if (string.IsNullOrWhiteSpace(dto.Answer))
            return "Cevap zorunludur.";
        if (dto.Answer.Trim().Length > 4000)
            return "Cevap en fazla 4000 karakter olabilir.";
        return null;
    }

    private static System.Linq.Expressions.Expression<Func<FaqItem, FaqItemDto>> Map => x => new FaqItemDto
    {
        Id = x.Id,
        Question = x.Question,
        Answer = x.Answer,
        DisplayOrder = x.DisplayOrder,
        IsActive = x.IsActive
    };
}
