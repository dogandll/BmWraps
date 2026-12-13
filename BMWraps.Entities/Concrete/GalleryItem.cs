namespace BMWraps.Entities.Concrete;

public class GalleryItem : BaseEntity
{
    public string ImagePath { get; set; } = string.Empty;
    public string? Title { get; set; }
    public string? AltText { get; set; }
    public string? LinkUrl { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;
}
