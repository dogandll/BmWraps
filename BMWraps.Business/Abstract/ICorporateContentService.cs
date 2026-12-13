using BMWraps.Business.DTOs;

namespace BMWraps.Business.Abstract;

public interface ICorporateContentService
{
    Task<IReadOnlyList<CorporatePageListItemDto>> ListAsync(CancellationToken cancellationToken = default);
    Task<CorporatePageDto?> GetForEditAsync(string key, CancellationToken cancellationToken = default);
    Task<CorporatePageDto?> GetForPublicAsync(string key, CancellationToken cancellationToken = default);
    Task<(bool Success, string? Error)> UpdateAsync(CorporatePageDto dto, CancellationToken cancellationToken = default);
}
