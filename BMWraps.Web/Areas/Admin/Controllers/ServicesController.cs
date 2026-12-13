using BMWraps.Business.Abstract;
using BMWraps.Business.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BMWraps.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class ServicesController : Controller
{
    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg", ".jpeg", ".png", ".webp", ".gif"
    };

    private static readonly HashSet<string> AllowedContentTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "image/jpeg", "image/png", "image/webp", "image/gif"
    };

    private readonly IExtraServiceService _services;
    private readonly IWebHostEnvironment _env;

    public ServicesController(IExtraServiceService services, IWebHostEnvironment env)
    {
        _services = services;
        _env = env;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        ViewData["Title"] = "Ekstra Hizmetler";
        return View(await _services.ListAdminAsync(cancellationToken));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(8 * 1024 * 1024)]
    public async Task<IActionResult> Add(
        string? title,
        string? slug,
        string? badgeLabel,
        string? summary,
        string? detailText,
        string? includedItems,
        int? displayOrder,
        bool isActive,
        IFormFile? cardImage,
        IFormFile? heroImage,
        CancellationToken cancellationToken)
    {
        var (cardPath, cardError) = await SaveImageAsync(cardImage, required: true, cancellationToken);
        if (cardError is not null)
        {
            TempData["Error"] = cardError;
            return RedirectToAction(nameof(Index));
        }

        var (heroPath, heroError) = await SaveImageAsync(heroImage, required: false, cancellationToken);
        if (heroError is not null)
        {
            TempData["Error"] = heroError;
            return RedirectToAction(nameof(Index));
        }

        var (success, error) = await _services.CreateAsync(new ExtraServiceDto
        {
            Title = title ?? string.Empty,
            Slug = slug ?? string.Empty,
            BadgeLabel = badgeLabel,
            Summary = summary ?? string.Empty,
            DetailText = detailText ?? string.Empty,
            IncludedItems = includedItems ?? string.Empty,
            DisplayOrder = displayOrder ?? 0,
            IsActive = isActive,
            ImagePath = cardPath ?? string.Empty,
            HeroImagePath = heroPath
        }, cancellationToken);

        TempData[success ? "Success" : "Error"] = success ? "Hizmet eklendi." : error;
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var item = await _services.GetByIdAsync(id, cancellationToken);
        if (item is null)
            return NotFound();

        ViewData["Title"] = "Hizmet düzenle";
        return View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(8 * 1024 * 1024)]
    public async Task<IActionResult> Edit(
        ExtraServiceDto model,
        IFormFile? cardImage,
        IFormFile? heroImage,
        bool clearHero,
        CancellationToken cancellationToken)
    {
        if (cardImage is { Length: > 0 })
        {
            var (path, error) = await SaveImageAsync(cardImage, required: true, cancellationToken);
            if (error is not null)
            {
                TempData["Error"] = error;
                ViewData["Title"] = "Hizmet düzenle";
                return View(model);
            }

            model.ImagePath = path ?? model.ImagePath;
        }

        if (clearHero)
        {
            model.HeroImagePath = null;
        }
        else if (heroImage is { Length: > 0 })
        {
            var (path, error) = await SaveImageAsync(heroImage, required: true, cancellationToken);
            if (error is not null)
            {
                TempData["Error"] = error;
                ViewData["Title"] = "Hizmet düzenle";
                return View(model);
            }

            model.HeroImagePath = path;
        }

        var (success, saveError) = await _services.UpdateAsync(model, cancellationToken);
        if (!success)
        {
            TempData["Error"] = saveError;
            ViewData["Title"] = "Hizmet düzenle";
            return View(model);
        }

        TempData["Success"] = "Hizmet güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var (success, error) = await _services.DeleteAsync(id, cancellationToken);
        TempData[success ? "Success" : "Error"] = success ? "Hizmet silindi." : error;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Move(int id, int direction, CancellationToken cancellationToken)
    {
        await _services.MoveAsync(id, direction, cancellationToken);
        return RedirectToAction(nameof(Index));
    }

    private async Task<(string? Path, string? Error)> SaveImageAsync(IFormFile? file, bool required, CancellationToken cancellationToken)
    {
        if (file is null || file.Length == 0)
            return required ? (null, "Bir görsel seçin.") : (null, null);

        if (file.Length > 5 * 1024 * 1024)
            return (null, "Görsel en fazla 5 MB olabilir.");

        var extension = Path.GetExtension(file.FileName);
        var contentTypeOk = string.IsNullOrWhiteSpace(file.ContentType)
            || file.ContentType.Equals("application/octet-stream", StringComparison.OrdinalIgnoreCase)
            || AllowedContentTypes.Contains(file.ContentType);
        if (!AllowedExtensions.Contains(extension) || !contentTypeOk)
            return (null, "Yalnızca JPG, PNG, WEBP veya GIF yükleyebilirsiniz.");

        var folder = Path.Combine(_env.WebRootPath, "uploads", "services");
        Directory.CreateDirectory(folder);
        var fileName = $"{Guid.NewGuid():N}{extension.ToLowerInvariant()}";
        await using (var stream = System.IO.File.Create(Path.Combine(folder, fileName)))
            await file.CopyToAsync(stream, cancellationToken);

        return ($"/uploads/services/{fileName}", null);
    }
}
