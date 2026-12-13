using BMWraps.Business.Abstract;
using BMWraps.Business.DTOs;
using BMWraps.DataAccess.Context;
using BMWraps.Entities.Concrete;
using Microsoft.EntityFrameworkCore;

namespace BMWraps.Business.Concrete;

public class BrandLogoService : IBrandLogoService
{
    private readonly BmWrapsDbContext _db;

    public BrandLogoService(BmWrapsDbContext db) => _db = db;

    public async Task<IReadOnlyList<BrandLogoDto>> ListPublicAsync(CancellationToken cancellationToken = default)
    {
        await EnsureSeedAsync(cancellationToken);
        return await Query().ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<BrandLogoDto>> ListAdminAsync(CancellationToken cancellationToken = default)
    {
        await EnsureSeedAsync(cancellationToken);
        return await Query().ToListAsync(cancellationToken);
    }

    public async Task AddAsync(string imagePath, string? altText, int? displayOrder, CancellationToken cancellationToken = default)
    {
        await EnsureSeedAsync(cancellationToken);
        var order = displayOrder ?? ((await _db.BrandLogos.MaxAsync(x => (int?)x.DisplayOrder, cancellationToken) ?? 0) + 1);
        _db.BrandLogos.Add(new BrandLogo
        {
            ImagePath = imagePath,
            AltText = string.IsNullOrWhiteSpace(altText) ? null : altText.Trim(),
            DisplayOrder = order
        });
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var logo = await _db.BrandLogos.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (logo is null)
            return;

        logo.IsDeleted = true;
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task MoveAsync(int id, int direction, CancellationToken cancellationToken = default)
    {
        var items = await _db.BrandLogos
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

    private IQueryable<BrandLogoDto> Query() =>
        _db.BrandLogos.AsNoTracking()
            .OrderBy(x => x.DisplayOrder)
            .ThenBy(x => x.Id)
            .Select(x => new BrandLogoDto
            {
                Id = x.Id,
                ImagePath = x.ImagePath,
                AltText = x.AltText,
                DisplayOrder = x.DisplayOrder
            });

    private async Task EnsureSeedAsync(CancellationToken cancellationToken)
    {
        if (await _db.BrandLogos.IgnoreQueryFilters().AnyAsync(cancellationToken))
            return;

        var logos = Enumerable.Range(1, 16).Select(n => new BrandLogo
        {
            ImagePath = $"/theme/images/logo-brands/{n}.webp",
            AltText = $"Araç markası {n}",
            DisplayOrder = n
        });

        _db.BrandLogos.AddRange(logos);
        await _db.SaveChangesAsync(cancellationToken);
    }
}
