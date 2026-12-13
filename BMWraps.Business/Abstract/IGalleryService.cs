using BMWraps.Business.DTOs;

namespace BMWraps.Business.Abstract;

public interface IGalleryService
{
    Task<IReadOnlyList<GalleryItemDto>> ListPublicAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<GalleryItemDto>> ListAdminAsync(CancellationToken cancellationToken = default);
    Task AddAsync(string imagePath, string? title, string? altText, string? linkUrl, int? displayOrder, bool isActive, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    Task MoveAsync(int id, int direction, CancellationToken cancellationToken = default);
    Task SetActiveAsync(int id, bool isActive, CancellationToken cancellationToken = default);
}
