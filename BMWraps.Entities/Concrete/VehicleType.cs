namespace BMWraps.Entities.Concrete;

/// <summary>Araç tipi (Sedan, SUV, Hatchback...). Marka/model tutulmaz.</summary>
public class VehicleType : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? IconCssClass { get; set; }
    public string? ImagePath { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<VehicleTypeAreaPrice> AreaPrices { get; set; } = new List<VehicleTypeAreaPrice>();
    public ICollection<Quote> Quotes { get; set; } = new List<Quote>();
}
