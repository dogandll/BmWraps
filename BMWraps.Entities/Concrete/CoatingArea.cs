namespace BMWraps.Entities.Concrete;

/// <summary>Kaplama bölgesi (Kaput, Ön Tampon, Aynalar...).</summary>
public class CoatingArea : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Code { get; set; }
    public string? Description { get; set; }
    public string? IconCssClass { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<VehicleTypeAreaPrice> AreaPrices { get; set; } = new List<VehicleTypeAreaPrice>();
}
