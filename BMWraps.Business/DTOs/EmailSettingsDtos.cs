namespace BMWraps.Business.DTOs;

public class EmailSettingsDto
{
    public int Id { get; set; }
    public bool IsEnabled { get; set; }
    public string SmtpHost { get; set; } = string.Empty;
    public int SmtpPort { get; set; } = 587;
    public bool UseSsl { get; set; } = true;
    public string Username { get; set; } = string.Empty;
    /// <summary>Boş bırakılırsa mevcut şifre korunur.</summary>
    public string? Password { get; set; }
    public bool HasPassword { get; set; }
    public string FromEmail { get; set; } = string.Empty;
    public string FromDisplayName { get; set; } = "BMWraps";
    public string NotifyToEmail { get; set; } = string.Empty;
    public bool NotifyOnContact { get; set; } = true;
}
