namespace BMWraps.Entities.Concrete;

/// <summary>
/// Tek satırlık SMTP / e-posta bildirim ayarları (admin panelinden yönetilir).
/// </summary>
public class EmailSettings : BaseEntity
{
    public bool IsEnabled { get; set; }
    public string SmtpHost { get; set; } = string.Empty;
    public int SmtpPort { get; set; } = 587;
    public bool UseSsl { get; set; } = true;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FromEmail { get; set; } = string.Empty;
    public string FromDisplayName { get; set; } = "BMWraps";
    /// <summary>İletişim formu ve bildirimlerin gideceği adres.</summary>
    public string NotifyToEmail { get; set; } = string.Empty;
    public bool NotifyOnContact { get; set; } = true;
}
