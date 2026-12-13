namespace BMWraps.Entities.Concrete;

/// <summary>Cam filmi seçeneği (marka / opaklık / kapsam).</summary>
public class WindowFilmOption : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Brand { get; set; }
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<Quote> Quotes { get; set; } = new List<Quote>();
}
