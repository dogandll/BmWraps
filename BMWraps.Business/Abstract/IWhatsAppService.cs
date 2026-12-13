using BMWraps.Business.DTOs;

namespace BMWraps.Business.Abstract;

public interface IWhatsAppService
{
    Task<WhatsAppSettingsDto> GetAsync(CancellationToken cancellationToken = default);
    Task<(bool Success, string? Error)> UpdateAsync(WhatsAppSettingsDto dto, CancellationToken cancellationToken = default);
    Task<WhatsAppButtonDto?> GetPublicButtonAsync(CancellationToken cancellationToken = default);
}
