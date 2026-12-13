using System.Globalization;
using System.Net;
using System.Text.RegularExpressions;
using BMWraps.Business.Abstract;
using BMWraps.Business.DTOs;
using BMWraps.DataAccess.Context;
using BMWraps.Entities.Concrete;
using Microsoft.EntityFrameworkCore;

namespace BMWraps.Business.Concrete;

public class ShopContactService : IShopContactService
{
    public const string DefaultEmbedUrl =
        "https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d188.01067450060913!2d28.965720737761178!3d41.06525920352557!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x14cab7cfedf5b1b5%3A0xe17bf18897434183!2sBM-WRAPS%20PPF%20-%20Cam%20Filmi!5e0!3m2!1str!2str!4v1797191886782!5m2!1str!2str";

    private readonly BmWrapsDbContext _db;

    public ShopContactService(BmWrapsDbContext db) => _db = db;

    public async Task<ShopContactDto> GetAsync(CancellationToken cancellationToken = default)
    {
        var s = await EnsureAsync(cancellationToken);
        return Map(s);
    }

    public async Task<(bool Success, string? Error)> UpdateAsync(ShopContactDto dto, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(dto.ShopName))
            return (false, "Dükkan adı zorunludur.");
        if (string.IsNullOrWhiteSpace(dto.Phone))
            return (false, "Telefon zorunludur.");
        if (string.IsNullOrWhiteSpace(dto.Email))
            return (false, "E-posta zorunludur.");
        if (string.IsNullOrWhiteSpace(dto.Address))
            return (false, "Adres zorunludur.");
        if (dto.Latitude is < -90 or > 90)
            return (false, "Enlem -90 ile 90 arasında olmalıdır.");
        if (dto.Longitude is < -180 or > 180)
            return (false, "Boylam -180 ile 180 arasında olmalıdır.");
        if (dto.MapZoom is < 3 or > 20)
            return (false, "Harita yakınlığı 3–20 arasında olmalıdır.");
        if (!TryNormalizeEmbedUrl(dto.GoogleMapsEmbedUrl, out var embedUrl, out var embedError))
            return (false, embedError);

        var s = await EnsureAsync(cancellationToken);
        s.ShopName = dto.ShopName.Trim();
        s.Phone = dto.Phone.Trim();
        s.Email = dto.Email.Trim();
        s.Address = dto.Address.Trim();
        s.WorkingHoursText = string.IsNullOrWhiteSpace(dto.WorkingHoursText) ? null : dto.WorkingHoursText.Trim();
        s.Latitude = dto.Latitude;
        s.Longitude = dto.Longitude;
        s.MapZoom = dto.MapZoom;
        s.GoogleMapsEmbedUrl = embedUrl;
        await _db.SaveChangesAsync(cancellationToken);
        return (true, null);
    }

    private async Task<ShopContactSettings> EnsureAsync(CancellationToken cancellationToken)
    {
        var existing = await _db.ShopContactSettings.FirstOrDefaultAsync(cancellationToken);
        if (existing is null)
        {
            existing = new ShopContactSettings { GoogleMapsEmbedUrl = DefaultEmbedUrl };
            _db.ShopContactSettings.Add(existing);
            await _db.SaveChangesAsync(cancellationToken);
            return existing;
        }

        if (string.IsNullOrWhiteSpace(existing.GoogleMapsEmbedUrl))
        {
            existing.GoogleMapsEmbedUrl = DefaultEmbedUrl;
            await _db.SaveChangesAsync(cancellationToken);
        }

        return existing;
    }

    /// <summary>
    /// iframe snippet or a bare URL. Only an https Google Maps embed URL is kept.
    /// </summary>
    public static bool TryNormalizeEmbedUrl(string? input, out string url, out string? error)
    {
        url = string.Empty;
        error = null;

        if (string.IsNullOrWhiteSpace(input))
        {
            error = "Google Haritalar yerleştirme bağlantısı zorunludur.";
            return false;
        }

        var text = input.Trim();
        if (text.Contains('<', StringComparison.Ordinal))
        {
            var match = Regex.Match(text, @"src\s*=\s*[""']([^""']+)[""']", RegexOptions.IgnoreCase);
            if (!match.Success)
            {
                error = "iframe içinden bir src adresi okunamadı. Yalnızca Google Haritalar yerleştirme bağlantısı kaydedilir.";
                return false;
            }

            text = match.Groups[1].Value;
        }

        text = WebUtility.HtmlDecode(text).Trim();
        if (text.Length > 2000 || !Uri.TryCreate(text, UriKind.Absolute, out var uri))
        {
            error = "Geçerli bir https Google Haritalar yerleştirme bağlantısı girin.";
            return false;
        }

        var host = uri.IdnHost;
        var allowedHost = host.Equals("www.google.com", StringComparison.OrdinalIgnoreCase)
            || host.Equals("google.com", StringComparison.OrdinalIgnoreCase);
        var path = uri.AbsolutePath.TrimEnd('/');
        if (!uri.Scheme.Equals("https", StringComparison.OrdinalIgnoreCase)
            || !allowedHost
            || !path.Equals("/maps/embed", StringComparison.OrdinalIgnoreCase))
        {
            error = "Yalnızca https://www.google.com/maps/embed veya https://google.com/maps/embed bağlantısı kaydedilir.";
            return false;
        }

        url = text;
        return true;
    }

    private static ShopContactDto Map(ShopContactSettings s) => new()
    {
        Id = s.Id,
        ShopName = s.ShopName,
        Phone = s.Phone,
        Email = s.Email,
        Address = s.Address,
        WorkingHoursText = s.WorkingHoursText,
        Latitude = s.Latitude,
        Longitude = s.Longitude,
        MapZoom = s.MapZoom,
        GoogleMapsEmbedUrl = s.GoogleMapsEmbedUrl
    };
}
