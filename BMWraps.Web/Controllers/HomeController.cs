using System.Diagnostics;
using BMWraps.Business.Abstract;
using BMWraps.Business.DTOs;
using BMWraps.Web.Models;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace BMWraps.Web.Controllers;

public class HomeController : Controller
{
    private readonly IContactService _contacts;
    private readonly IShopContactService _shopContact;
    private readonly ICorporateContentService _corporate;
    private readonly IBrandLogoService _brandLogos;
    private readonly IGalleryService _gallery;
    private readonly IExtraServiceService _extraServices;
    private readonly IFaqService _faqs;
    private readonly IValidator<ContactCreateDto> _contactValidator;

    public HomeController(
        IContactService contacts,
        IShopContactService shopContact,
        ICorporateContentService corporate,
        IBrandLogoService brandLogos,
        IGalleryService gallery,
        IExtraServiceService extraServices,
        IFaqService faqs,
        IValidator<ContactCreateDto> contactValidator)
    {
        _contacts = contacts;
        _shopContact = shopContact;
        _corporate = corporate;
        _brandLogos = brandLogos;
        _gallery = gallery;
        _extraServices = extraServices;
        _faqs = faqs;
        _contactValidator = contactValidator;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        ViewBag.BrandLogos = await _brandLogos.ListPublicAsync(cancellationToken);
        ViewBag.Gallery = await _gallery.ListPublicAsync(cancellationToken);
        ViewBag.ExtraServices = await _extraServices.ListPublicAsync(cancellationToken);
        return View();
    }

    public Task<IActionResult> About(CancellationToken cancellationToken) =>
        CorporatePageAsync(BMWraps.Entities.Concrete.CorporatePage.AboutKey, cancellationToken);

    [HttpGet]
    public async Task<IActionResult> Contact(CancellationToken cancellationToken)
    {
        ViewData["Title"] = "İletişim";
        await LoadShopAsync(cancellationToken);
        return View(new ContactCreateDto());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Contact(ContactCreateDto model, CancellationToken cancellationToken)
    {
        ViewData["Title"] = "İletişim";
        await LoadShopAsync(cancellationToken);

        var validation = await _contactValidator.ValidateAsync(model, cancellationToken);
        if (!validation.IsValid)
        {
            foreach (var validationError in validation.Errors)
                ModelState.AddModelError(validationError.PropertyName, validationError.ErrorMessage);
            return View(model);
        }

        var (success, createError) = await _contacts.CreateAsync(model, cancellationToken);
        if (!success)
        {
            ModelState.AddModelError(string.Empty, createError ?? "Mesaj gönderilemedi.");
            return View(model);
        }

        TempData["Success"] = "Mesajınız alındı. Teşekkür ederiz.";
        return RedirectToAction(nameof(Contact));
    }

    public async Task<IActionResult> Faq(CancellationToken cancellationToken)
    {
        ViewData["Title"] = "SSS";
        return View(await _faqs.GetActiveAsync(cancellationToken));
    }

    public Task<IActionResult> Privacy(CancellationToken cancellationToken) =>
        CorporatePageAsync(BMWraps.Entities.Concrete.CorporatePage.PrivacyKey, cancellationToken);

    public Task<IActionResult> Kvkk(CancellationToken cancellationToken) =>
        CorporatePageAsync(BMWraps.Entities.Concrete.CorporatePage.KvkkKey, cancellationToken);

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    private async Task<IActionResult> CorporatePageAsync(string key, CancellationToken cancellationToken)
    {
        var page = await _corporate.GetForPublicAsync(key, cancellationToken);
        if (page is null)
            return NotFound();

        ViewData["Title"] = page.Title;
        return View("Corporate", page);
    }

    private async Task LoadShopAsync(CancellationToken cancellationToken)
    {
        ViewBag.Shop = await _shopContact.GetAsync(cancellationToken);
    }
}
