using BMWraps.Business.Abstract;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BMWraps.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class BrandLogosController : Controller
{
    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg", ".jpeg", ".png", ".webp", ".gif"
    };

    private static readonly HashSet<string> AllowedContentTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "image/jpeg", "image/png", "image/webp", "image/gif"
    };

    private readonly IBrandLogoService _logos;
    private readonly IWebHostEnvironment _env;

    public BrandLogosController(IBrandLogoService logos, IWebHostEnvironment env)
    {
        _logos = logos;
        _env = env;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        ViewData["Title"] = "Araç Logoları";
        return View(await _logos.ListAdminAsync(cancellationToken));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(5 * 1024 * 1024)]
    public async Task<IActionResult> Add(IFormFile? file, string? altText, int? displayOrder, CancellationToken cancellationToken)
    {
        if (file is null || file.Length == 0)
        {
            TempData["Error"] = "Bir logo dosyası seçin.";
            return RedirectToAction(nameof(Index));
        }

        if (file.Length > 5 * 1024 * 1024)
        {
            TempData["Error"] = "Logo en fazla 5 MB olabilir.";
            return RedirectToAction(nameof(Index));
        }

        var extension = Path.GetExtension(file.FileName);
        var contentTypeOk = string.IsNullOrWhiteSpace(file.ContentType)
            || file.ContentType.Equals("application/octet-stream", StringComparison.OrdinalIgnoreCase)
            || AllowedContentTypes.Contains(file.ContentType);
        if (!AllowedExtensions.Contains(extension) || !contentTypeOk)
        {
            TempData["Error"] = "Yalnızca JPG, PNG, WEBP veya GIF yükleyebilirsiniz.";
            return RedirectToAction(nameof(Index));
        }

        var folder = Path.Combine(_env.WebRootPath, "uploads", "brand-logos");
        Directory.CreateDirectory(folder);
        var fileName = $"{Guid.NewGuid():N}{extension.ToLowerInvariant()}";
        var fullPath = Path.Combine(folder, fileName);
        await using (var stream = System.IO.File.Create(fullPath))
            await file.CopyToAsync(stream, cancellationToken);

        await _logos.AddAsync($"/uploads/brand-logos/{fileName}", altText, displayOrder, cancellationToken);
        TempData["Success"] = "Logo eklendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await _logos.DeleteAsync(id, cancellationToken);
        TempData["Success"] = "Logo silindi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Move(int id, int direction, CancellationToken cancellationToken)
    {
        await _logos.MoveAsync(id, direction, cancellationToken);
        return RedirectToAction(nameof(Index));
    }
}
