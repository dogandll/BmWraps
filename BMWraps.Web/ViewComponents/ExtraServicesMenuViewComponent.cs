using BMWraps.Business.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace BMWraps.Web.ViewComponents;

public class ExtraServicesMenuViewComponent : ViewComponent
{
    private readonly IExtraServiceService _services;

    public ExtraServicesMenuViewComponent(IExtraServiceService services) => _services = services;

    public async Task<IViewComponentResult> InvokeAsync(string variant = "header")
    {
        ViewData["Variant"] = variant;
        var items = await _services.ListPublicAsync(HttpContext.RequestAborted);
        return View(items);
    }
}
