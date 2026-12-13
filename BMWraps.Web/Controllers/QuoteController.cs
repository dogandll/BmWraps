using BMWraps.Business.Abstract;
using BMWraps.Business.DTOs;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace BMWraps.Web.Controllers;

public class QuoteController : Controller
{
    private readonly ICatalogService _catalog;
    private readonly IQuoteService _quotes;
    private readonly IScheduleService _schedule;
    private readonly IValidator<QuoteCreateRequestDto> _createValidator;

    public QuoteController(
        ICatalogService catalog,
        IQuoteService quotes,
        IScheduleService schedule,
        IValidator<QuoteCreateRequestDto> createValidator)
    {
        _catalog = catalog;
        _quotes = quotes;
        _schedule = schedule;
        _createValidator = createValidator;
    }

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        ViewData["Title"] = "Fiyat Teklifi";
        var catalog = await _catalog.GetWizardCatalogAsync(cancellationToken);
        return View(catalog);
    }

    [HttpGet]
    public async Task<IActionResult> Areas(int vehicleTypeId, CancellationToken cancellationToken)
    {
        if (vehicleTypeId <= 0) return BadRequest();
        var areas = await _catalog.GetAreasWithPricesAsync(vehicleTypeId, cancellationToken);
        return Json(areas);
    }

    [HttpGet]
    public async Task<IActionResult> Schedule(CancellationToken cancellationToken)
    {
        var calendar = await _schedule.GetPublicCalendarAsync(cancellationToken);
        return Json(calendar);
    }

    [HttpPost]
    public async Task<IActionResult> Calculate([FromBody] QuoteCalculateRequestDto request, CancellationToken cancellationToken)
    {
        var result = await _quotes.CalculateAsync(request, cancellationToken);
        return Json(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] QuoteCreateRequestDto request, CancellationToken cancellationToken)
    {
        var validation = await _createValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            return Json(new QuoteCreateResultDto
            {
                Success = false,
                ErrorMessage = string.Join(" ", validation.Errors.Select(e => e.ErrorMessage))
            });
        }

        var result = await _quotes.CreateAsync(request, cancellationToken);
        return Json(result);
    }

    [HttpGet]
    public IActionResult Success(string? quoteNumber, decimal? total)
    {
        ViewData["Title"] = "Teklif Alındı";
        ViewBag.QuoteNumber = quoteNumber;
        ViewBag.Total = total;
        return View();
    }
}
