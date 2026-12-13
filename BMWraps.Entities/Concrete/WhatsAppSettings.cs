namespace BMWraps.Entities.Concrete;

/// <summary>
/// Tek satırlık yüzen WhatsApp butonu ayarları.
/// </summary>
public class WhatsAppSettings : BaseEntity
{
    public bool IsVisible { get; set; } = true;

    /// <summary>Ülke koduyla birlikte yalnızca rakamlar. Örnek: 905551234567.</summary>
    public string Phone { get; set; } = string.Empty;

    public string ButtonText { get; set; } = "WhatsApp'tan Yaz";

    /// <summary>left veya right. Varsayılan sağ alt.</summary>
    public string Position { get; set; } = "right";

    public string? PrefillMessage { get; set; }
}
