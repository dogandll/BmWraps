using BMWraps.Business.Abstract;
using BMWraps.Business.DTOs;
using BMWraps.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace BMWraps.Web.Controllers;

public class HizmetController : Controller
{
    private readonly IExtraServiceService _services;

    public HizmetController(IExtraServiceService services) => _services = services;

    [HttpGet("/hizmet/{slug}")]
    public async Task<IActionResult> Detail(string slug, CancellationToken cancellationToken)
    {
        var service = await _services.GetBySlugAsync(slug, cancellationToken);
        if (service is null)
            return NotFound();

        var others = (await _services.ListPublicAsync(cancellationToken))
            .Where(x => x.Id != service.Id)
            .ToList();

        ViewData["Title"] = service.Title;
        ViewData["Description"] = service.Summary;
        return View(new ServiceDetailPage { Service = service, Others = others });
    }
}
