namespace BMWraps.Entities.Concrete;

public class BrandLogo : BaseEntity
{
    public string ImagePath { get; set; } = string.Empty;
    public string? AltText { get; set; }
    public int DisplayOrder { get; set; }
}
