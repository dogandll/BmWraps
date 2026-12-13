using System.Net;
using System.Net.Mail;
using System.Text;
using BMWraps.Business.Abstract;
using BMWraps.Business.DTOs;
using BMWraps.DataAccess.Context;
using BMWraps.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BMWraps.Business.Concrete;

public class EmailService : IEmailService
{
    private readonly BmWrapsDbContext _db;
    private readonly ILogger<EmailService> _logger;

    public EmailService(BmWrapsDbContext db, ILogger<EmailService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<EmailSettingsDto> GetSettingsAsync(CancellationToken cancellationToken = default)
    {
        var s = await EnsureAsync(cancellationToken);
        return Map(s);
    }

    public async Task<(bool Success, string? Error)> UpdateSettingsAsync(EmailSettingsDto dto, CancellationToken cancellationToken = default)
    {
        if (dto.IsEnabled)
        {
            if (string.IsNullOrWhiteSpace(dto.SmtpHost))
                return (false, "SMTP sunucu adresi zorunludur.");
            if (dto.SmtpPort is < 1 or > 65535)
                return (false, "SMTP portu geçersiz.");
            if (string.IsNullOrWhiteSpace(dto.FromEmail))
                return (false, "Gönderen e-posta zorunludur.");
            if (string.IsNullOrWhiteSpace(dto.NotifyToEmail))
                return (false, "Bildirim alıcı e-postası zorunludur.");
        }

        var s = await EnsureAsync(cancellationToken);
        s.IsEnabled = dto.IsEnabled;
        s.SmtpHost = (dto.SmtpHost ?? string.Empty).Trim();
        s.SmtpPort = dto.SmtpPort;
        s.UseSsl = dto.UseSsl;
        s.Username = (dto.Username ?? string.Empty).Trim();
        if (!string.IsNullOrWhiteSpace(dto.Password))
            s.Password = dto.Password;
        s.FromEmail = (dto.FromEmail ?? string.Empty).Trim();
        s.FromDisplayName = string.IsNullOrWhiteSpace(dto.FromDisplayName) ? "BMWraps" : dto.FromDisplayName.Trim();
        s.NotifyToEmail = (dto.NotifyToEmail ?? string.Empty).Trim();
        s.NotifyOnContact = dto.NotifyOnContact;
        await _db.SaveChangesAsync(cancellationToken);
        return (true, null);
    }

    public async Task<(bool Success, string? Error)> SendAsync(
        string to,
        string subject,
        string htmlBody,
        string? replyTo = null,
        CancellationToken cancellationToken = default)
    {
        var s = await EnsureAsync(cancellationToken);
        if (!s.IsEnabled)
            return (false, "E-posta gönderimi kapalı. Admin panelinden SMTP ayarlarını açın.");

        if (string.IsNullOrWhiteSpace(s.SmtpHost) || string.IsNullOrWhiteSpace(s.FromEmail))
            return (false, "SMTP ayarları eksik.");

        try
        {
            using var message = new MailMessage
            {
                From = new MailAddress(s.FromEmail, s.FromDisplayName, Encoding.UTF8),
                Subject = subject,
                Body = htmlBody,
                IsBodyHtml = true,
                BodyEncoding = Encoding.UTF8,
                SubjectEncoding = Encoding.UTF8
            };
            message.To.Add(to.Trim());
            if (!string.IsNullOrWhiteSpace(replyTo))
                message.ReplyToList.Add(replyTo.Trim());

            using var client = new SmtpClient(s.SmtpHost, s.SmtpPort)
            {
                EnableSsl = s.UseSsl,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = false
            };

            if (!string.IsNullOrWhiteSpace(s.Username))
                client.Credentials = new NetworkCredential(s.Username, s.Password);

            await client.SendMailAsync(message, cancellationToken);
            return (true, null);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "E-posta gönderilemedi: {To}", to);
            return (false, $"E-posta gönderilemedi: {ex.Message}");
        }
    }

    public async Task<(bool Success, string? Error)> SendTestAsync(string? toOverride = null, CancellationToken cancellationToken = default)
    {
        var s = await EnsureAsync(cancellationToken);
        var to = string.IsNullOrWhiteSpace(toOverride) ? s.NotifyToEmail : toOverride.Trim();
        if (string.IsNullOrWhiteSpace(to))
            return (false, "Test için alıcı e-posta girin veya bildirim adresini kaydedin.");

        var body = """
            <p>Bu bir <strong>BMWraps</strong> test e-postasıdır.</p>
            <p>SMTP ayarlarınız doğru çalışıyor. İletişim formu mesajları bu altyapı üzerinden size ulaşacak.</p>
            """;

        return await SendAsync(to, "BMWraps — Test e-postası", body, cancellationToken: cancellationToken);
    }

    public async Task NotifyContactMessageAsync(
        string fullName,
        string email,
        string? phone,
        string subject,
        string message,
        CancellationToken cancellationToken = default)
    {
        var s = await EnsureAsync(cancellationToken);
        if (!s.IsEnabled || !s.NotifyOnContact || string.IsNullOrWhiteSpace(s.NotifyToEmail))
            return;

        var safeName = WebUtility.HtmlEncode(fullName);
        var safeEmail = WebUtility.HtmlEncode(email);
        var safePhone = WebUtility.HtmlEncode(phone ?? "-");
        var safeSubject = WebUtility.HtmlEncode(subject);
        var safeMessage = WebUtility.HtmlEncode(message).Replace("\n", "<br/>");

        var html = $"""
            <h2>Yeni iletişim formu mesajı</h2>
            <p><strong>Ad Soyad:</strong> {safeName}</p>
            <p><strong>E-posta:</strong> {safeEmail}</p>
            <p><strong>Telefon:</strong> {safePhone}</p>
            <p><strong>Konu:</strong> {safeSubject}</p>
            <hr/>
            <p>{safeMessage}</p>
            """;

        var (ok, error) = await SendAsync(
            s.NotifyToEmail,
            $"BMWraps iletişim: {subject}",
            html,
            replyTo: email,
            cancellationToken);

        if (!ok)
            _logger.LogWarning("İletişim mesajı e-postası gönderilemedi: {Error}", error);
    }

    private async Task<EmailSettings> EnsureAsync(CancellationToken cancellationToken)
    {
        var existing = await _db.EmailSettings.FirstOrDefaultAsync(cancellationToken);
        if (existing is not null)
            return existing;

        existing = new EmailSettings();
        _db.EmailSettings.Add(existing);
        await _db.SaveChangesAsync(cancellationToken);
        return existing;
    }

    private static EmailSettingsDto Map(EmailSettings s) => new()
    {
        Id = s.Id,
        IsEnabled = s.IsEnabled,
        SmtpHost = s.SmtpHost,
        SmtpPort = s.SmtpPort,
        UseSsl = s.UseSsl,
        Username = s.Username,
        Password = null,
        HasPassword = !string.IsNullOrEmpty(s.Password),
        FromEmail = s.FromEmail,
        FromDisplayName = s.FromDisplayName,
        NotifyToEmail = s.NotifyToEmail,
        NotifyOnContact = s.NotifyOnContact
    };
}
