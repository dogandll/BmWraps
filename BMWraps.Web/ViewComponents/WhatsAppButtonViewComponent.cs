using BMWraps.Business.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace BMWraps.Web.ViewComponents;

public class WhatsAppButtonViewComponent : ViewComponent
{
    private readonly IWhatsAppService _whatsApp;

    public WhatsAppButtonViewComponent(IWhatsAppService whatsApp) => _whatsApp = whatsApp;

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var button = await _whatsApp.GetPublicButtonAsync(HttpContext.RequestAborted);
        if (button is null)
            return Content(string.Empty);

        return View(button);
    }
}
