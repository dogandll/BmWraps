namespace BMWraps.Business.DTOs;

public static class ScheduleDefaults
{
    /// <summary>Müşteri ve admin takviminde gösterilen ileri gün sayısı (sabit).</summary>
    public const int PublicDaysAhead = 15;
    public static readonly TimeSpan DefaultWorkStart = new(9, 0, 0);
    public static readonly TimeSpan DefaultWorkEnd = new(19, 0, 0);
    public const int DefaultSlotMinutes = 120;
    public const string DefaultWorkingDays = "1,2,3,4,5,6";
}

public class WorkingHoursDto
{
    public int Id { get; set; }
    public string WorkStart { get; set; } = "09:00";
    public string WorkEnd { get; set; } = "19:00";
    public int SlotDurationMinutes { get; set; } = 120;
    public string WorkingDaysCsv { get; set; } = ScheduleDefaults.DefaultWorkingDays;
    public int DaysAhead { get; set; } = ScheduleDefaults.PublicDaysAhead;
    public List<string> GeneratedSampleSlots { get; set; } = new();
}

public class SlotOptionDto
{
    public string Date { get; set; } = string.Empty;
    public string DateLabel { get; set; } = string.Empty;
    public string DayName { get; set; } = string.Empty;
    public string TimeSlot { get; set; } = string.Empty;
    public string Status { get; set; } = "Available";
    public string StatusLabel { get; set; } = "Müsait";
    public bool IsSelectable { get; set; }
}

public class DayScheduleDto
{
    public string Date { get; set; } = string.Empty;
    public string DateLabel { get; set; } = string.Empty;
    public string DayName { get; set; } = string.Empty;
    public bool IsSunday { get; set; }
    public int AvailableCount { get; set; }
    public List<SlotOptionDto> Slots { get; set; } = new();
}

public class AdminSlotRowDto
{
    public int? Id { get; set; }
    public string Date { get; set; } = string.Empty;
    public string DateLabel { get; set; } = string.Empty;
    public string DayName { get; set; } = string.Empty;
    public string TimeSlot { get; set; } = string.Empty;
    public string Status { get; set; } = "Available";
    public string StatusLabel { get; set; } = "Müsait";
    public string? Reason { get; set; }
    public int? QuoteId { get; set; }
    public string? QuoteNumber { get; set; }
    public string? CustomerName { get; set; }
}
