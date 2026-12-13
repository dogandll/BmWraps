using BMWraps.Business.Abstract;
using BMWraps.Entities.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BMWraps.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class QuotesController : Controller
{
    private readonly IQuoteService _quotes;

    public QuotesController(IQuoteService quotes) => _quotes = quotes;

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var list = await _quotes.GetAllAsync(cancellationToken);
        return View(list);
    }

    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        var quote = await _quotes.GetByIdAsync(id, cancellationToken);
        if (quote is null) return NotFound();
        return View(quote);
    }

    [HttpPost]
    public async Task<IActionResult> UpdateStatus(int id, QuoteStatus status, string? adminNotes, CancellationToken cancellationToken)
    {
        await _quotes.UpdateStatusAsync(id, status, adminNotes, cancellationToken);
        TempData["Success"] = "Teklif durumu güncellendi.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    public async Task<IActionResult> UpdatePrices(int id, Dictionary<int, decimal> itemPrices, CancellationToken cancellationToken)
    {
        var ok = await _quotes.UpdateItemPricesAsync(id, itemPrices, cancellationToken);
        TempData["Success"] = ok
            ? "Teklif kalem fiyatları güncellendi. Toplam yeniden hesaplandı."
            : "Teklif bulunamadı.";
        return RedirectToAction(nameof(Details), new { id });
    }
}
