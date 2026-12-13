using BMWraps.Business.DTOs;

namespace BMWraps.Business.Abstract;

public interface IFaqService
{
    Task<IReadOnlyList<FaqItemDto>> GetActiveAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<FaqItemDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<FaqItemDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<(bool Success, string? Error)> CreateAsync(FaqItemDto dto, CancellationToken cancellationToken = default);
    Task<(bool Success, string? Error)> UpdateAsync(FaqItemDto dto, CancellationToken cancellationToken = default);
    Task<(bool Success, string? Error)> DeleteAsync(int id, CancellationToken cancellationToken = default);
    Task MoveAsync(int id, int direction, CancellationToken cancellationToken = default);
}
