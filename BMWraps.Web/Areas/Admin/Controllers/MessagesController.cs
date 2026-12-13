using BMWraps.Business.Abstract;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BMWraps.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class MessagesController : Controller
{
    private readonly IContactService _contacts;

    public MessagesController(IContactService contacts) => _contacts = contacts;

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
        => View(await _contacts.GetAllAsync(cancellationToken));

    [HttpPost]
    public async Task<IActionResult> MarkRead(int id, CancellationToken cancellationToken)
    {
        await _contacts.MarkReadAsync(id, cancellationToken);
        return RedirectToAction(nameof(Index));
    }
}
