namespace BMWraps.Entities.Concrete;

/// <summary>
/// Tek satırlık çalışma saati ayarı. Slotlar bu aralık + süreye göre üretilir.
/// WorkingDaysCsv: 1=Pzt ... 7=Paz (ISO), örn. "1,2,3,4,5,6"
/// </summary>
public class WorkingHoursSettings : BaseEntity
{
    public TimeSpan WorkStart { get; set; } = new(9, 0, 0);
    public TimeSpan WorkEnd { get; set; } = new(19, 0, 0);
    public int SlotDurationMinutes { get; set; } = 120;
    public string WorkingDaysCsv { get; set; } = "1,2,3,4,5,6";
    public int DaysAhead { get; set; } = 15;
}
