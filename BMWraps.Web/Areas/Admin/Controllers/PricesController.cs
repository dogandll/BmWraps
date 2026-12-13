using BMWraps.Business.Abstract;
using BMWraps.Business.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BMWraps.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class PricesController : Controller
{
    private readonly ICatalogService _catalog;

    public PricesController(ICatalogService catalog) => _catalog = catalog;

    public async Task<IActionResult> Index(int? vehicleTypeId, CancellationToken cancellationToken)
    {
        var packages = await _catalog.GetPackagesAsync(false, cancellationToken);
        var films = await _catalog.GetWindowFilmsAsync(false, cancellationToken);
        var vehicleTypes = await _catalog.GetVehicleTypesAsync(false, cancellationToken);
        var areaPrices = await _catalog.GetAreaPricesAsync(cancellationToken);

        if (vehicleTypeId is > 0)
            areaPrices = areaPrices.Where(x => x.VehicleTypeId == vehicleTypeId).ToList();

        ViewBag.Packages = packages;
        ViewBag.WindowFilms = films;
        ViewBag.VehicleTypes = vehicleTypes;
        ViewBag.AreaPrices = areaPrices;
        ViewBag.SelectedVehicleTypeId = vehicleTypeId;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreatePackage(PpfPackageDto model, int? vehicleTypeId, CancellationToken cancellationToken)
    {
        var (ok, error) = await _catalog.CreatePackageAsync(model, cancellationToken);
        TempData["Success"] = ok
            ? "PPF paketi eklendi. Yeni tekliflerde kullanılabilir."
            : error;
        return RedirectToAction(nameof(Index), new { vehicleTypeId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdatePackage(PpfPackageDto model, int? vehicleTypeId, CancellationToken cancellationToken)
    {
        var (ok, error) = await _catalog.UpdatePackageAsync(model, cancellationToken);
        TempData["Success"] = ok
            ? "PPF paketi güncellendi. Yeni teklifler bu bilgileri kullanır."
            : error;
        return RedirectToAction(nameof(Index), new { vehicleTypeId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeletePackage(int id, int? vehicleTypeId, CancellationToken cancellationToken)
    {
        var (ok, error) = await _catalog.DeletePackageAsync(id, cancellationToken);
        TempData["Success"] = ok
            ? "PPF paketi silindi."
            : error;
        return RedirectToAction(nameof(Index), new { vehicleTypeId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateWindowFilm(WindowFilmOptionDto model, int? vehicleTypeId, CancellationToken cancellationToken)
    {
        var (ok, error) = await _catalog.CreateWindowFilmAsync(model, cancellationToken);
        TempData["Success"] = ok
            ? "Cam filmi seçeneği eklendi. Yeni tekliflerde kullanılabilir."
            : error;
        return RedirectToAction(nameof(Index), new { vehicleTypeId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateWindowFilm(WindowFilmOptionDto model, int? vehicleTypeId, CancellationToken cancellationToken)
    {
        var (ok, error) = await _catalog.UpdateWindowFilmAsync(model, cancellationToken);
        TempData["Success"] = ok
            ? "Cam filmi seçeneği güncellendi. Yeni teklifler bu bilgileri kullanır."
            : error;
        return RedirectToAction(nameof(Index), new { vehicleTypeId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteWindowFilm(int id, int? vehicleTypeId, CancellationToken cancellationToken)
    {
        var (ok, error) = await _catalog.DeleteWindowFilmAsync(id, cancellationToken);
        TempData["Success"] = ok
            ? "Cam filmi seçeneği silindi."
            : error;
        return RedirectToAction(nameof(Index), new { vehicleTypeId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateArea(int id, decimal price, int? vehicleTypeId, CancellationToken cancellationToken)
    {
        if (price < 0)
        {
            TempData["Success"] = "Fiyat negatif olamaz.";
            return RedirectToAction(nameof(Index), new { vehicleTypeId });
        }

        await _catalog.UpdateAreaPriceAsync(id, price, cancellationToken);
        TempData["Success"] = "Kaplama alanı fiyatı güncellendi. Yeni teklifler bu fiyatı kullanır.";
        return RedirectToAction(nameof(Index), new { vehicleTypeId });
    }
}
