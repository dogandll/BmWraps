using BMWraps.Business.Abstract;
using BMWraps.Business.DTOs;
using BMWraps.DataAccess.Context;
using BMWraps.Entities.Concrete;
using Microsoft.EntityFrameworkCore;

namespace BMWraps.Business.Concrete;

public class GalleryService : IGalleryService
{
    private static readonly string[] SeedImages =
    [
        "/theme/images/gallery/l2.webp",
        "/theme/images/gallery/l3.webp",
        "/theme/images/gallery/l4.webp",
        "/theme/images/gallery/l5.webp"
    ];

    private readonly BmWrapsDbContext _db;

    public GalleryService(BmWrapsDbContext db) => _db = db;

    public async Task<IReadOnlyList<GalleryItemDto>> ListPublicAsync(CancellationToken cancellationToken = default)
    {
        await EnsureSeedAsync(cancellationToken);
        return await Query().Where(x => x.IsActive).ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<GalleryItemDto>> ListAdminAsync(CancellationToken cancellationToken = default)
    {
        await EnsureSeedAsync(cancellationToken);
        return await Query().ToListAsync(cancellationToken);
    }

    public async Task AddAsync(string imagePath, string? title, string? altText, string? linkUrl, int? displayOrder, bool isActive, CancellationToken cancellationToken = default)
    {
        await EnsureSeedAsync(cancellationToken);
        var order = displayOrder ?? ((await _db.GalleryItems.MaxAsync(x => (int?)x.DisplayOrder, cancellationToken) ?? 0) + 1);
        _db.GalleryItems.Add(new GalleryItem
        {
            ImagePath = imagePath,
            Title = Clean(title),
            AltText = Clean(altText),
            LinkUrl = Clean(linkUrl),
            DisplayOrder = order,
            IsActive = isActive
        });
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var item = await _db.GalleryItems.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (item is null)
            return;

        item.IsDeleted = true;
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task MoveAsync(int id, int direction, CancellationToken cancellationToken = default)
    {
        var items = await _db.GalleryItems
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

    public async Task SetActiveAsync(int id, bool isActive, CancellationToken cancellationToken = default)
    {
        var item = await _db.GalleryItems.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (item is null)
            return;

        item.IsActive = isActive;
        await _db.SaveChangesAsync(cancellationToken);
    }

    private IQueryable<GalleryItemDto> Query() =>
        _db.GalleryItems.AsNoTracking()
            .OrderBy(x => x.DisplayOrder)
            .ThenBy(x => x.Id)
            .Select(x => new GalleryItemDto
            {
                Id = x.Id,
                ImagePath = x.ImagePath,
                Title = x.Title,
                AltText = x.AltText,
                LinkUrl = x.LinkUrl,
                DisplayOrder = x.DisplayOrder,
                IsActive = x.IsActive
            });

    private async Task EnsureSeedAsync(CancellationToken cancellationToken)
    {
        if (await _db.GalleryItems.IgnoreQueryFilters().AnyAsync(cancellationToken))
            return;

        var items = SeedImages.Select((path, index) => new GalleryItem
        {
            ImagePath = path,
            AltText = $"BMWraps galeri {index + 1}",
            DisplayOrder = index + 1,
            IsActive = true
        });

        _db.GalleryItems.AddRange(items);
        await _db.SaveChangesAsync(cancellationToken);
    }

    private static string? Clean(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
