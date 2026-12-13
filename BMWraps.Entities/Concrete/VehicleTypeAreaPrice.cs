namespace BMWraps.Entities.Concrete;

/// <summary>Araç tipi + kaplama alanı kombinasyonunun güncel fiyatı.</summary>
public class VehicleTypeAreaPrice : BaseEntity
{
    public int VehicleTypeId { get; set; }
    public int CoatingAreaId { get; set; }
    public decimal Price { get; set; }
    public bool IsActive { get; set; } = true;

    public VehicleType VehicleType { get; set; } = null!;
    public CoatingArea CoatingArea { get; set; } = null!;
}
