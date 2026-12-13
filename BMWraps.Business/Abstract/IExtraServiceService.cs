using BMWraps.Business.DTOs;

namespace BMWraps.Business.Abstract;

public interface IExtraServiceService
{
    Task<IReadOnlyList<ExtraServiceDto>> ListPublicAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ExtraServiceDto>> ListAdminAsync(CancellationToken cancellationToken = default);
    Task<ExtraServiceDto?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default);
    Task<ExtraServiceDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<(bool Success, string? Error)> CreateAsync(ExtraServiceDto dto, CancellationToken cancellationToken = default);
    Task<(bool Success, string? Error)> UpdateAsync(ExtraServiceDto dto, CancellationToken cancellationToken = default);
    Task<(bool Success, string? Error)> DeleteAsync(int id, CancellationToken cancellationToken = default);
    Task MoveAsync(int id, int direction, CancellationToken cancellationToken = default);
}
