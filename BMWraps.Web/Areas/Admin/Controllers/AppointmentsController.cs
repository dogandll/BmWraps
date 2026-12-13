using BMWraps.Business.Abstract;
using BMWraps.Entities.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BMWraps.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class AppointmentsController : Controller
{
    private readonly IAppointmentService _appointments;

    public AppointmentsController(IAppointmentService appointments) => _appointments = appointments;

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
        => View(await _appointments.GetAllAsync(cancellationToken));

    [HttpPost]
    public async Task<IActionResult> UpdateStatus(int id, AppointmentStatus status, string? adminNotes, CancellationToken cancellationToken)
    {
        await _appointments.UpdateStatusAsync(id, status, adminNotes, cancellationToken);
        TempData["Success"] = "Randevu güncellendi.";
        return RedirectToAction(nameof(Index));
    }
}
