using BMWraps.Business.Abstract;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BMWraps.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class GalleryController : Controller
{
    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg", ".jpeg", ".png", ".webp", ".gif"
    };

    private static readonly HashSet<string> AllowedContentTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "image/jpeg", "image/png", "image/webp", "image/gif"
    };

    private readonly IGalleryService _gallery;
    private readonly IWebHostEnvironment _env;

    public GalleryController(IGalleryService gallery, IWebHostEnvironment env)
    {
        _gallery = gallery;
        _env = env;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        ViewData["Title"] = "Galeri";
        return View(await _gallery.ListAdminAsync(cancellationToken));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(5 * 1024 * 1024)]
    public async Task<IActionResult> Add(IFormFile? file, string? title, string? altText, string? linkUrl, int? displayOrder, bool isActive, CancellationToken cancellationToken)
    {
        if (file is null || file.Length == 0)
        {
            TempData["Error"] = "Bir görsel dosyası seçin.";
            return RedirectToAction(nameof(Index));
        }

        if (file.Length > 5 * 1024 * 1024)
        {
            TempData["Error"] = "Görsel en fazla 5 MB olabilir.";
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

        if (!TryNormalizeLink(linkUrl, out var normalizedLink, out var linkError))
        {
            TempData["Error"] = linkError;
            return RedirectToAction(nameof(Index));
        }

        var folder = Path.Combine(_env.WebRootPath, "uploads", "gallery");
        Directory.CreateDirectory(folder);
        var fileName = $"{Guid.NewGuid():N}{extension.ToLowerInvariant()}";
        var fullPath = Path.Combine(folder, fileName);
        await using (var stream = System.IO.File.Create(fullPath))
            await file.CopyToAsync(stream, cancellationToken);

        await _gallery.AddAsync($"/uploads/gallery/{fileName}", title, altText, normalizedLink, displayOrder, isActive, cancellationToken);
        TempData["Success"] = "Proje eklendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await _gallery.DeleteAsync(id, cancellationToken);
        TempData["Success"] = "Proje silindi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Move(int id, int direction, CancellationToken cancellationToken)
    {
        await _gallery.MoveAsync(id, direction, cancellationToken);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetActive(int id, bool isActive, CancellationToken cancellationToken)
    {
        await _gallery.SetActiveAsync(id, isActive, cancellationToken);
        TempData["Success"] = isActive ? "Proje yayına alındı." : "Proje gizlendi.";
        return RedirectToAction(nameof(Index));
    }

    private static bool TryNormalizeLink(string? link, out string? normalized, out string? error)
    {
        normalized = null;
        error = null;
        if (string.IsNullOrWhiteSpace(link))
            return true;

        var value = link.Trim();
        if (value.Length > 500)
        {
            error = "Bağlantı en fazla 500 karakter olabilir.";
            return false;
        }

        if (value.StartsWith('/') && !value.StartsWith("//"))
        {
            normalized = value;
            return true;
        }

        if (Uri.TryCreate(value, UriKind.Absolute, out var uri)
            && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
        {
            normalized = value;
            return true;
        }

        error = "Bağlantı boş bırakılabilir veya http(s) ya da site içi (/) bir adres olmalıdır.";
        return false;
    }
}
