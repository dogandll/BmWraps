namespace BMWraps.Business.DTOs;

public class BrandLogoDto
{
    public int Id { get; set; }
    public string ImagePath { get; set; } = string.Empty;
    public string? AltText { get; set; }
    public int DisplayOrder { get; set; }
}
