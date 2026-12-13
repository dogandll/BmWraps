using BMWraps.Business.Abstract;
using BMWraps.Business.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BMWraps.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class ShopContactController : Controller
{
    private readonly IShopContactService _shopContact;

    public ShopContactController(IShopContactService shopContact) => _shopContact = shopContact;

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        ViewData["Title"] = "Dükkan Konumu";
        var model = await _shopContact.GetAsync(cancellationToken);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(ShopContactDto model, CancellationToken cancellationToken)
    {
        var (ok, error) = await _shopContact.UpdateAsync(model, cancellationToken);
        if (ok)
            TempData["Success"] = "Dükkan konum ve iletişim bilgileri kaydedildi.";
        else
            TempData["Error"] = error;
        return RedirectToAction(nameof(Index));
    }
}
