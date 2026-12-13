using BMWraps.Business.Abstract;
using BMWraps.Business.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BMWraps.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class FaqsController : Controller
{
    private readonly IFaqService _faqs;

    public FaqsController(IFaqService faqs) => _faqs = faqs;

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        ViewData["Title"] = "SSS";
        return View(await _faqs.GetAllAsync(cancellationToken));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(string? question, string? answer, int? displayOrder, bool isActive, CancellationToken cancellationToken)
    {
        var (success, error) = await _faqs.CreateAsync(new FaqItemDto
        {
            Question = question ?? string.Empty,
            Answer = answer ?? string.Empty,
            DisplayOrder = displayOrder ?? 0,
            IsActive = isActive
        }, cancellationToken);

        TempData[success ? "Success" : "Error"] = success ? "Soru eklendi." : error;
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var item = await _faqs.GetByIdAsync(id, cancellationToken);
        if (item is null)
            return NotFound();

        ViewData["Title"] = "SSS düzenle";
        return View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(FaqItemDto model, CancellationToken cancellationToken)
    {
        var (success, error) = await _faqs.UpdateAsync(model, cancellationToken);
        if (!success)
        {
            TempData["Error"] = error;
            ViewData["Title"] = "SSS düzenle";
            return View(model);
        }

        TempData["Success"] = "Soru güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var (success, error) = await _faqs.DeleteAsync(id, cancellationToken);
        TempData[success ? "Success" : "Error"] = success ? "Soru silindi." : error;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Move(int id, int direction, CancellationToken cancellationToken)
    {
        await _faqs.MoveAsync(id, direction, cancellationToken);
        return RedirectToAction(nameof(Index));
    }
}
