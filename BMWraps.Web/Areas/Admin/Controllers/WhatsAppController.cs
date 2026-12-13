using BMWraps.Business.Abstract;
using BMWraps.Business.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BMWraps.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class WhatsAppController : Controller
{
    private readonly IWhatsAppService _whatsApp;

    public WhatsAppController(IWhatsAppService whatsApp) => _whatsApp = whatsApp;

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        ViewData["Title"] = "WhatsApp";
        var model = await _whatsApp.GetAsync(cancellationToken);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(WhatsAppSettingsDto model, CancellationToken cancellationToken)
    {
        var (ok, error) = await _whatsApp.UpdateAsync(model, cancellationToken);
        if (ok)
            TempData["Success"] = "WhatsApp butonu kaydedildi.";
        else
            TempData["Error"] = error;
        return RedirectToAction(nameof(Index));
    }
}
