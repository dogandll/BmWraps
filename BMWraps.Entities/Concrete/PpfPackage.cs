namespace BMWraps.Entities.Concrete;

/// <summary>PPF markası / paket (örn. XPEL Premium).</summary>
public class PpfPackage : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Brand { get; set; }
    public string? Description { get; set; }
    public string? WarrantyText { get; set; }
    public decimal BasePrice { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<Quote> Quotes { get; set; } = new List<Quote>();
}
