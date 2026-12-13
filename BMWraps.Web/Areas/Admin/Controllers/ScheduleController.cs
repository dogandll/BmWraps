using BMWraps.Business.Abstract;
using BMWraps.Business.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BMWraps.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class ScheduleController : Controller
{
    private readonly IScheduleService _schedule;

    public ScheduleController(IScheduleService schedule) => _schedule = schedule;

    public async Task<IActionResult> Index(string? date, CancellationToken cancellationToken)
    {
        ViewData["Title"] = "Randevu Çizelgesi";
        var days = await _schedule.GetAdminDayOptionsAsync(cancellationToken);
        var selected = date;
        if (string.IsNullOrWhiteSpace(selected) || days.All(d => d.Date != selected))
            selected = days.FirstOrDefault()?.Date;

        IReadOnlyList<AdminSlotRowDto> slots = Array.Empty<AdminSlotRowDto>();
        if (!string.IsNullOrWhiteSpace(selected) && DateTime.TryParse(selected, out var d))
            slots = await _schedule.GetAdminSlotsForDateAsync(d, cancellationToken);

        ViewBag.Days = days;
        ViewBag.SelectedDate = selected;
        ViewBag.WorkingHours = await _schedule.GetWorkingHoursAsync(cancellationToken);
        return View(slots);
    }

    [HttpPost]
    public async Task<IActionResult> SaveWorkingHours(WorkingHoursDto model, string[]? workingDays, CancellationToken cancellationToken)
    {
        model.WorkingDaysCsv = workingDays is { Length: > 0 }
            ? string.Join(",", workingDays)
            : string.Empty;

        var (ok, error) = await _schedule.UpdateWorkingHoursAsync(model, cancellationToken);
        TempData["Success"] = ok
            ? $"Çalışma saatleri kaydedildi. Önümüzdeki {ScheduleDefaults.PublicDaysAhead} gün için slotlar otomatik üretilir."
            : error;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Block(string date, string timeSlot, string? reason, string? walkInName, CancellationToken cancellationToken)
    {
        if (!DateTime.TryParse(date, out var d))
        {
            TempData["Success"] = "Geçersiz tarih.";
            return RedirectToAction(nameof(Index), new { date });
        }

        var note = !string.IsNullOrWhiteSpace(walkInName)
            ? $"Plansız: {walkInName.Trim()}" + (string.IsNullOrWhiteSpace(reason) ? "" : $" — {reason.Trim()}")
            : reason;

        var (ok, error) = await _schedule.BlockSlotAsync(d, timeSlot, note, cancellationToken);
        TempData["Success"] = ok
            ? "Slot kapatıldı. Müşteriler bu saati dolu görecek."
            : error;
        return RedirectToAction(nameof(Index), new { date });
    }

    [HttpPost]
    public async Task<IActionResult> Unblock(string date, string timeSlot, CancellationToken cancellationToken)
    {
        if (!DateTime.TryParse(date, out var d))
        {
            TempData["Success"] = "Geçersiz tarih.";
            return RedirectToAction(nameof(Index), new { date });
        }

        var (ok, error) = await _schedule.UnblockSlotAsync(d, timeSlot, cancellationToken);
        TempData["Success"] = ok ? "Slot yeniden müsait." : error;
        return RedirectToAction(nameof(Index), new { date });
    }
}
