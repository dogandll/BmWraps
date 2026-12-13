using BMWraps.Business.Abstract;
using BMWraps.Business.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BMWraps.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class EmailSettingsController : Controller
{
    private readonly IEmailService _email;

    public EmailSettingsController(IEmailService email) => _email = email;

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        ViewData["Title"] = "E-posta Ayarları";
        var model = await _email.GetSettingsAsync(cancellationToken);
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Save(EmailSettingsDto model, CancellationToken cancellationToken)
    {
        var (ok, error) = await _email.UpdateSettingsAsync(model, cancellationToken);
        TempData["Success"] = ok
            ? "E-posta ayarları kaydedildi."
            : error;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> SendTest(string? testTo, CancellationToken cancellationToken)
    {
        var (ok, error) = await _email.SendTestAsync(testTo, cancellationToken);
        TempData["Success"] = ok
            ? "Test e-postası gönderildi. Gelen kutunuzu kontrol edin."
            : error;
        return RedirectToAction(nameof(Index));
    }
}
