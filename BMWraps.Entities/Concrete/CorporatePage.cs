namespace BMWraps.Entities.Concrete;

/// <summary>
/// Kurumsal sayfa (Hakkımızda, Gizlilik Politikası, KVKK). Tek kayıt, anahtarla ayrılır.
/// </summary>
public class CorporatePage : BaseEntity
{
    public const string AboutKey = "about";
    public const string PrivacyKey = "privacy";
    public const string KvkkKey = "kvkk";

    public string Key { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Subtitle { get; set; }
    public string? Heading { get; set; }
    public string? Intro { get; set; }

    public ICollection<CorporateSection> Sections { get; set; } = new List<CorporateSection>();
}
