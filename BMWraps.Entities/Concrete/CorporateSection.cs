namespace BMWraps.Entities.Concrete;

/// <summary>
/// Kurumsal sayfa içindeki düzenlenebilir bölüm (başlık + metin).
/// </summary>
public class CorporateSection : BaseEntity
{
    public int CorporatePageId { get; set; }
    public string? Heading { get; set; }
    public string Body { get; set; } = string.Empty;
    public int DisplayOrder { get; set; }

    public CorporatePage Page { get; set; } = null!;
}
