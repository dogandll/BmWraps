using BMWraps.Entities.Enums;

namespace BMWraps.Entities.Concrete;

/// <summary>
/// Randevu çizelgesi kaydı.
/// Blocked: admin kapattı (dış iş vb.) — müşteri "Dolu" görür.
/// Booked: bir teklifle rezerve edildi.
/// </summary>
public class ScheduleSlot : BaseEntity
{
    public DateTime SlotDate { get; set; }
    public string TimeSlot { get; set; } = string.Empty;
    public ScheduleSlotStatus Status { get; set; } = ScheduleSlotStatus.Blocked;
    public string? Reason { get; set; }
    public int? QuoteId { get; set; }

    public Quote? Quote { get; set; }
}
