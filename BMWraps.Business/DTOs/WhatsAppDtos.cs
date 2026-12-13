using BMWraps.Business;

namespace BMWraps.Business.DTOs;

public class WhatsAppSettingsDto
{
    public int Id { get; set; }
    public bool IsVisible { get; set; } = true;
    public string Phone { get; set; } = string.Empty;
    public string ButtonText { get; set; } = WhatsAppLink.DefaultButtonText;
    public string Position { get; set; } = WhatsAppLink.PositionRight;
    public string? PrefillMessage { get; set; }
}

public class WhatsAppButtonDto
{
    public string Href { get; set; } = string.Empty;
    public string Label { get; set; } = WhatsAppLink.DefaultButtonText;
    public string Position { get; set; } = WhatsAppLink.PositionRight;
}
