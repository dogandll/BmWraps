using BMWraps.Entities.Enums;

namespace BMWraps.Entities.Concrete;

public class AppointmentRequest : BaseEntity
{
    public int? QuoteId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public string CustomerPhone { get; set; } = string.Empty;
    public DateTime PreferredDate { get; set; }
    public string? PreferredTimeSlot { get; set; }
    public string? Message { get; set; }
    public AppointmentStatus Status { get; set; } = AppointmentStatus.Pending;
    public string? AdminNotes { get; set; }

    public Quote? Quote { get; set; }
}
