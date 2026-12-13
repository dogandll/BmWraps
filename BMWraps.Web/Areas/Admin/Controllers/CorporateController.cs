using BMWraps.Business.Abstract;
using BMWraps.Business.DTOs;
using BMWraps.Entities.Concrete;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BMWraps.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class CorporateController : Controller
{
    private readonly ICorporateContentService _corporate;

    public CorporateController(ICorporateContentService corporate) => _corporate = corporate;

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        ViewData["Title"] = "Kurumsal Sayfalar";
        var pages = await _corporate.ListAsync(cancellationToken);
        return View(pages);
    }

    public async Task<IActionResult> Edit(string key, CancellationToken cancellationToken)
    {
        var page = await _corporate.GetForEditAsync(key, cancellationToken);
        if (page is null)
            return NotFound();

        ViewData["Title"] = page.Title;
        return View(page);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(CorporatePageDto model, CancellationToken cancellationToken)
    {
        if (!IsKnownKey(model.Key))
            return NotFound();

        var (ok, error) = await _corporate.UpdateAsync(model, cancellationToken);
        if (!ok)
        {
            TempData["Error"] = error;
            return RedirectToAction(nameof(Edit), new { key = model.Key });
        }

        TempData["Success"] = "Kurumsal sayfa kaydedildi.";
        return RedirectToAction(nameof(Edit), new { key = model.Key });
    }

    private static bool IsKnownKey(string? key) =>
        key is CorporatePage.AboutKey or CorporatePage.PrivacyKey or CorporatePage.KvkkKey;
}
