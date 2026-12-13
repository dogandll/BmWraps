using BMWraps.Business.DTOs;

namespace BMWraps.Business.Abstract;

public interface IEmailService
{
    Task<EmailSettingsDto> GetSettingsAsync(CancellationToken cancellationToken = default);
    Task<(bool Success, string? Error)> UpdateSettingsAsync(EmailSettingsDto dto, CancellationToken cancellationToken = default);
    Task<(bool Success, string? Error)> SendAsync(string to, string subject, string htmlBody, string? replyTo = null, CancellationToken cancellationToken = default);
    Task<(bool Success, string? Error)> SendTestAsync(string? toOverride = null, CancellationToken cancellationToken = default);
    Task NotifyContactMessageAsync(string fullName, string email, string? phone, string subject, string message, CancellationToken cancellationToken = default);
}
