using BMWraps.Business.DTOs;

namespace BMWraps.Business.Abstract;

public interface IBrandLogoService
{
    Task<IReadOnlyList<BrandLogoDto>> ListPublicAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<BrandLogoDto>> ListAdminAsync(CancellationToken cancellationToken = default);
    Task AddAsync(string imagePath, string? altText, int? displayOrder, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    Task MoveAsync(int id, int direction, CancellationToken cancellationToken = default);
}
