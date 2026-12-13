namespace BMWraps.Business.DTOs;

public class ExtraServiceDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? BadgeLabel { get; set; }
    public string ImagePath { get; set; } = string.Empty;
    public string? HeroImagePath { get; set; }
    public string Summary { get; set; } = string.Empty;
    public string DetailText { get; set; } = string.Empty;
    public string IncludedItems { get; set; } = string.Empty;
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;

    public string HeroImage => string.IsNullOrWhiteSpace(HeroImagePath) ? ImagePath : HeroImagePath;
}
