namespace BMWraps.Business.DTOs;

public class CorporatePageDto
{
    public int Id { get; set; }
    public string Key { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Subtitle { get; set; }
    public string? Heading { get; set; }
    public string? Intro { get; set; }
    public List<CorporateSectionDto> Sections { get; set; } = [];
    public ShopContactDto? Shop { get; set; }
}

public class CorporateSectionDto
{
    public int Id { get; set; }
    public string? Heading { get; set; }
    public string Body { get; set; } = string.Empty;
    public int DisplayOrder { get; set; }
}

public class CorporatePageListItemDto
{
    public string Key { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
}
