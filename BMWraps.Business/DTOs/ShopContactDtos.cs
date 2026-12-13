namespace BMWraps.Business.DTOs;

public class ShopContactDto
{
    public int Id { get; set; }
    public string ShopName { get; set; } = "BMWraps";
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string? WorkingHoursText { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public int MapZoom { get; set; } = 15;
    public string? GoogleMapsEmbedUrl { get; set; }

    public string DirectionsUrl =>
        $"https://www.google.com/maps/dir/?api=1&destination={Latitude.ToString(System.Globalization.CultureInfo.InvariantCulture)},{Longitude.ToString(System.Globalization.CultureInfo.InvariantCulture)}";
}
