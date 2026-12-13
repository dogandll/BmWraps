namespace BMWraps.Entities.Concrete;

/// <summary>
/// Tek satırlık dükkan iletişim ve harita konumu.
/// </summary>
public class ShopContactSettings : BaseEntity
{
    public string ShopName { get; set; } = "BMWraps";
    public string Phone { get; set; } = "+90 555 123 45 67";
    public string Email { get; set; } = "info@bmwraps.com";
    public string Address { get; set; } = "İstanbul, Türkiye";
    public string? WorkingHoursText { get; set; } = "Pzt–Cmt 09:00–19:00";
    public double Latitude { get; set; } = 41.0082;
    public double Longitude { get; set; } = 28.9784;
    public int MapZoom { get; set; } = 15;

    /// <summary>https://www.google.com/maps/embed adresi. iframe HTML saklanmaz.</summary>
    public string? GoogleMapsEmbedUrl { get; set; }
}
