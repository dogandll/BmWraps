using System.Globalization;
using BMWraps.Business.Abstract;
using BMWraps.Business.DTOs;
using BMWraps.DataAccess.Context;
using BMWraps.Entities.Concrete;
using BMWraps.Entities.Enums;
using Microsoft.EntityFrameworkCore;

namespace BMWraps.Business.Concrete;

public class ScheduleService : IScheduleService
{
    private readonly BmWrapsDbContext _db;
    private static readonly CultureInfo Tr = new("tr-TR");

    public ScheduleService(BmWrapsDbContext db) => _db = db;

    public async Task<WorkingHoursDto> GetWorkingHoursAsync(CancellationToken cancellationToken = default)
    {
        var settings = await EnsureSettingsAsync(cancellationToken);
        var dto = MapSettings(settings);
        dto.GeneratedSampleSlots = GenerateTimeSlots(settings).ToList();
        return dto;
    }

    public async Task<(bool Success, string? Error)> UpdateWorkingHoursAsync(WorkingHoursDto dto, CancellationToken cancellationToken = default)
    {
        if (!TimeSpan.TryParse(dto.WorkStart, out var start) || !TimeSpan.TryParse(dto.WorkEnd, out var end))
            return (false, "Çalışma saatleri geçersiz (örn. 09:00).");

        if (end <= start)
            return (false, "Bitiş saati başlangıçtan sonra olmalıdır.");

        if (dto.SlotDurationMinutes is < 30 or > 480)
            return (false, "Slot süresi 30-480 dakika arasında olmalıdır.");

        var days = ParseWorkingDays(dto.WorkingDaysCsv);
        if (days.Count == 0)
            return (false, "En az bir çalışma günü seçin.");

        var settings = await EnsureSettingsAsync(cancellationToken);
        settings.WorkStart = start;
        settings.WorkEnd = end;
        settings.SlotDurationMinutes = dto.SlotDurationMinutes;
        settings.WorkingDaysCsv = string.Join(",", days.OrderBy(x => x));
        settings.DaysAhead = ScheduleDefaults.PublicDaysAhead;
        await _db.SaveChangesAsync(cancellationToken);
        return (true, null);
    }

    public async Task<IReadOnlyList<DayScheduleDto>> GetPublicCalendarAsync(CancellationToken cancellationToken = default)
    {
        var settings = await EnsureSettingsAsync(cancellationToken);
        var today = DateTime.Today;
        var from = today.AddDays(1);
        var to = today.AddDays(ScheduleDefaults.PublicDaysAhead);
        return await BuildDaySchedulesAsync(from, to, settings, publicView: true, cancellationToken);
    }

    public async Task<IReadOnlyList<DayScheduleDto>> GetAdminDayOptionsAsync(CancellationToken cancellationToken = default)
    {
        var settings = await EnsureSettingsAsync(cancellationToken);
        var from = DateTime.Today;
        var to = DateTime.Today.AddDays(ScheduleDefaults.PublicDaysAhead);
        return await BuildDaySchedulesAsync(from, to, settings, publicView: false, cancellationToken);
    }

    public async Task<IReadOnlyList<AdminSlotRowDto>> GetAdminSlotsForDateAsync(DateTime date, CancellationToken cancellationToken = default)
    {
        date = date.Date;
        var settings = await EnsureSettingsAsync(cancellationToken);
        if (!IsWorkingDay(date, settings))
            return Array.Empty<AdminSlotRowDto>();

        var map = await LoadSlotMapAsync(date, date, cancellationToken);
        var rows = new List<AdminSlotRowDto>();
        foreach (var time in GenerateTimeSlots(settings))
        {
            map.TryGetValue(Key(date, time), out var existing);
            var status = existing?.Status ?? ScheduleSlotStatus.Available;
            rows.Add(new AdminSlotRowDto
            {
                Id = existing?.Id,
                Date = date.ToString("yyyy-MM-dd"),
                DateLabel = date.ToString("dd.MM.yyyy"),
                DayName = date.ToString("dddd", Tr),
                TimeSlot = time,
                Status = status.ToString(),
                StatusLabel = status switch
                {
                    ScheduleSlotStatus.Booked => "Rezerve (teklif)",
                    ScheduleSlotStatus.Blocked => "Kapalı (plansız)",
                    _ => "Müsait"
                },
                Reason = existing?.Reason,
                QuoteId = existing?.QuoteId,
                QuoteNumber = existing?.Quote?.QuoteNumber,
                CustomerName = existing?.Quote?.CustomerName
            });
        }

        return rows;
    }

    public async Task<bool> IsSlotAvailableAsync(DateTime date, string timeSlot, CancellationToken cancellationToken = default)
    {
        date = date.Date;
        var today = DateTime.Today;
        if (date <= today || date > today.AddDays(ScheduleDefaults.PublicDaysAhead))
            return false;

        var settings = await EnsureSettingsAsync(cancellationToken);
        if (!IsWorkingDay(date, settings))
            return false;

        var validSlots = GenerateTimeSlots(settings);
        if (!validSlots.Contains(timeSlot))
            return false;

        var existing = await _db.ScheduleSlots.AsNoTracking()
            .FirstOrDefaultAsync(x => x.SlotDate == date && x.TimeSlot == timeSlot, cancellationToken);

        // Kayıt yoksa müsait; Blocked (plansız) veya Booked (teklif) ise seçilemez
        return existing is null || existing.Status == ScheduleSlotStatus.Available;
    }

    public async Task<(bool Success, string? Error)> BlockSlotAsync(DateTime date, string timeSlot, string? reason, CancellationToken cancellationToken = default)
    {
        date = date.Date;
        var settings = await EnsureSettingsAsync(cancellationToken);
        if (!GenerateTimeSlots(settings).Contains(timeSlot))
            return (false, "Seçilen saat çalışma saatleri dışındadır.");

        var slot = await _db.ScheduleSlots
            .FirstOrDefaultAsync(x => x.SlotDate == date && x.TimeSlot == timeSlot, cancellationToken);

        if (slot is not null && slot.Status == ScheduleSlotStatus.Booked)
            return (false, "Bu slot bir teklifle rezerve. Önce teklifi iptal edin.");

        if (slot is null)
        {
            _db.ScheduleSlots.Add(new ScheduleSlot
            {
                SlotDate = date,
                TimeSlot = timeSlot,
                Status = ScheduleSlotStatus.Blocked,
                Reason = string.IsNullOrWhiteSpace(reason) ? "Plansız randevu / dış iş" : reason.Trim()
            });
        }
        else
        {
            slot.Status = ScheduleSlotStatus.Blocked;
            slot.Reason = string.IsNullOrWhiteSpace(reason) ? "Plansız randevu / dış iş" : reason.Trim();
            slot.QuoteId = null;
        }

        await _db.SaveChangesAsync(cancellationToken);
        return (true, null);
    }

    public async Task<(bool Success, string? Error)> UnblockSlotAsync(DateTime date, string timeSlot, CancellationToken cancellationToken = default)
    {
        date = date.Date;
        var slot = await _db.ScheduleSlots
            .FirstOrDefaultAsync(x => x.SlotDate == date && x.TimeSlot == timeSlot, cancellationToken);

        if (slot is null)
            return (true, null);

        if (slot.Status == ScheduleSlotStatus.Booked)
            return (false, "Rezerve slot açılamaz. Teklif üzerinden yönetin.");

        _db.ScheduleSlots.Remove(slot);
        await _db.SaveChangesAsync(cancellationToken);
        return (true, null);
    }

    public async Task<(bool Success, string? Error)> BookSlotAsync(DateTime date, string timeSlot, int quoteId, CancellationToken cancellationToken = default)
    {
        date = date.Date;
        if (!await IsSlotAvailableAsync(date, timeSlot, cancellationToken))
            return (false, "Seçilen randevu saati dolu. Lütfen başka bir saat seçin.");

        var slot = await _db.ScheduleSlots
            .FirstOrDefaultAsync(x => x.SlotDate == date && x.TimeSlot == timeSlot, cancellationToken);

        if (slot is null)
        {
            _db.ScheduleSlots.Add(new ScheduleSlot
            {
                SlotDate = date,
                TimeSlot = timeSlot,
                Status = ScheduleSlotStatus.Booked,
                QuoteId = quoteId,
                Reason = "Teklif ile rezerve"
            });
        }
        else
        {
            slot.Status = ScheduleSlotStatus.Booked;
            slot.QuoteId = quoteId;
            slot.Reason = "Teklif ile rezerve";
        }

        await _db.SaveChangesAsync(cancellationToken);
        return (true, null);
    }

    private async Task<IReadOnlyList<DayScheduleDto>> BuildDaySchedulesAsync(
        DateTime from,
        DateTime to,
        WorkingHoursSettings settings,
        bool publicView,
        CancellationToken cancellationToken)
    {
        var map = await LoadSlotMapAsync(from, to, cancellationToken);
        var timeSlots = GenerateTimeSlots(settings);
        var days = new List<DayScheduleDto>();

        for (var d = from; d <= to; d = d.AddDays(1))
        {
            if (!IsWorkingDay(d, settings))
                continue;

            var day = new DayScheduleDto
            {
                Date = d.ToString("yyyy-MM-dd"),
                DateLabel = d.ToString("dd MMMM yyyy", Tr),
                DayName = d.ToString("dddd", Tr)
            };

            foreach (var time in timeSlots)
            {
                map.TryGetValue(Key(d, time), out var existing);
                var status = existing?.Status ?? ScheduleSlotStatus.Available;
                var busy = status is ScheduleSlotStatus.Blocked or ScheduleSlotStatus.Booked;
                day.Slots.Add(new SlotOptionDto
                {
                    Date = day.Date,
                    DateLabel = day.DateLabel,
                    DayName = day.DayName,
                    TimeSlot = time,
                    Status = busy ? (status == ScheduleSlotStatus.Booked ? "Booked" : "Blocked") : "Available",
                    StatusLabel = publicView
                        ? (busy ? "Dolu" : "Müsait")
                        : status switch
                        {
                            ScheduleSlotStatus.Booked => "Rezerve",
                            ScheduleSlotStatus.Blocked => "Kapalı",
                            _ => "Müsait"
                        },
                    IsSelectable = !busy
                });
            }

            day.AvailableCount = day.Slots.Count(s => s.IsSelectable);
            days.Add(day);
        }

        return days;
    }

    private async Task<WorkingHoursSettings> EnsureSettingsAsync(CancellationToken cancellationToken)
    {
        var settings = await _db.WorkingHoursSettings.FirstOrDefaultAsync(cancellationToken);
        if (settings is not null)
            return settings;

        settings = new WorkingHoursSettings
        {
            WorkStart = ScheduleDefaults.DefaultWorkStart,
            WorkEnd = ScheduleDefaults.DefaultWorkEnd,
            SlotDurationMinutes = ScheduleDefaults.DefaultSlotMinutes,
            WorkingDaysCsv = ScheduleDefaults.DefaultWorkingDays,
            DaysAhead = ScheduleDefaults.PublicDaysAhead
        };
        _db.WorkingHoursSettings.Add(settings);
        await _db.SaveChangesAsync(cancellationToken);
        return settings;
    }

    public static IReadOnlyList<string> GenerateTimeSlots(WorkingHoursSettings settings)
    {
        var list = new List<string>();
        var cursor = settings.WorkStart;
        var duration = TimeSpan.FromMinutes(settings.SlotDurationMinutes);
        while (cursor + duration <= settings.WorkEnd)
        {
            var end = cursor + duration;
            list.Add($"{FormatTime(cursor)}-{FormatTime(end)}");
            cursor = end;
        }

        return list;
    }

    private static string FormatTime(TimeSpan t) => $"{(int)t.TotalHours:00}:{t.Minutes:00}";

    private static WorkingHoursDto MapSettings(WorkingHoursSettings s) => new()
    {
        Id = s.Id,
        WorkStart = FormatTime(s.WorkStart),
        WorkEnd = FormatTime(s.WorkEnd),
        SlotDurationMinutes = s.SlotDurationMinutes,
        WorkingDaysCsv = s.WorkingDaysCsv,
        DaysAhead = ScheduleDefaults.PublicDaysAhead
    };

    private static HashSet<int> ParseWorkingDays(string? csv)
    {
        var set = new HashSet<int>();
        if (string.IsNullOrWhiteSpace(csv)) return set;
        foreach (var part in csv.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            if (int.TryParse(part, out var d) && d is >= 1 and <= 7)
                set.Add(d);
        }
        return set;
    }

    private static bool IsWorkingDay(DateTime date, WorkingHoursSettings settings)
    {
        // ISO: Monday=1 ... Sunday=7
        var iso = date.DayOfWeek == DayOfWeek.Sunday ? 7 : (int)date.DayOfWeek;
        return ParseWorkingDays(settings.WorkingDaysCsv).Contains(iso);
    }

    private async Task<Dictionary<string, ScheduleSlot>> LoadSlotMapAsync(DateTime from, DateTime to, CancellationToken cancellationToken)
    {
        var list = await _db.ScheduleSlots.AsNoTracking()
            .Include(x => x.Quote)
            .Where(x => x.SlotDate >= from && x.SlotDate <= to)
            .ToListAsync(cancellationToken);

        return list.ToDictionary(x => Key(x.SlotDate, x.TimeSlot), x => x);
    }

    private static string Key(DateTime date, string timeSlot)
        => $"{date:yyyy-MM-dd}|{timeSlot}";
}
