using BMWraps.Business.Abstract;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BMWraps.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class DashboardController : Controller
{
    private readonly IQuoteService _quotes;
    private readonly IScheduleService _schedule;
    private readonly IContactService _contacts;
    private readonly INotificationService _notifications;

    public DashboardController(
        IQuoteService quotes,
        IScheduleService schedule,
        IContactService contacts,
        INotificationService notifications)
    {
        _quotes = quotes;
        _schedule = schedule;
        _contacts = contacts;
        _notifications = notifications;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var quotes = await _quotes.GetAllAsync(cancellationToken);
        var days = await _schedule.GetAdminDayOptionsAsync(cancellationToken);
        var allSlots = days.SelectMany(d => d.Slots).ToList();
        var contacts = await _contacts.GetAllAsync(cancellationToken);

        ViewBag.QuoteCount = quotes.Count;
        ViewBag.NewQuoteCount = quotes.Count(q => q.Status == "New");
        ViewBag.AppointmentCount = allSlots.Count(s => s.Status == "Booked");
        ViewBag.BlockedSlotCount = allSlots.Count(s => s.Status == "Blocked");
        ViewBag.UnreadContactCount = contacts.Count(c => !c.IsRead);
        ViewBag.UnreadNotifications = await _notifications.GetUnreadCountAsync(cancellationToken);
        ViewBag.LatestQuotes = quotes.Take(8).ToList();

        return View();
    }
}
