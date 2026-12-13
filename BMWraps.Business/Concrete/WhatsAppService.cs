using BMWraps.Business.Abstract;
using BMWraps.Business.DTOs;
using BMWraps.DataAccess.Context;
using BMWraps.Entities.Concrete;
using Microsoft.EntityFrameworkCore;

namespace BMWraps.Business.Concrete;

public class WhatsAppService : IWhatsAppService
{
    private readonly BmWrapsDbContext _db;

    public WhatsAppService(BmWrapsDbContext db) => _db = db;

    public async Task<WhatsAppSettingsDto> GetAsync(CancellationToken cancellationToken = default)
    {
        var s = await EnsureAsync(cancellationToken);
        return Map(s);
    }

    public async Task<(bool Success, string? Error)> UpdateAsync(WhatsAppSettingsDto dto, CancellationToken cancellationToken = default)
    {
        var phone = string.Empty;
        if (!string.IsNullOrWhiteSpace(dto.Phone))
        {
            if (!WhatsAppLink.TryNormalizePhone(dto.Phone, out var digits))
                return (false, "Geçerli bir telefon numarası girin. Türkiye cep numarası 05xx olarak yazılabilir.");
            phone = digits;
        }

        var buttonText = string.IsNullOrWhiteSpace(dto.ButtonText)
            ? WhatsAppLink.DefaultButtonText
            : dto.ButtonText.Trim();
        if (buttonText.Length > 80)
            return (false, "Buton yazısı en fazla 80 karakter olabilir.");

        var message = string.IsNullOrWhiteSpace(dto.PrefillMessage) ? null : dto.PrefillMessage.Trim();
        if (message is { Length: > 300 })
            return (false, "Hazır mesaj en fazla 300 karakter olabilir.");

        var s = await EnsureAsync(cancellationToken);
        s.IsVisible = dto.IsVisible;
        s.Phone = phone;
        s.ButtonText = buttonText;
        s.Position = WhatsAppLink.NormalizePosition(dto.Position);
        s.PrefillMessage = message;
        await _db.SaveChangesAsync(cancellationToken);
        return (true, null);
    }

    public async Task<WhatsAppButtonDto?> GetPublicButtonAsync(CancellationToken cancellationToken = default)
    {
        var s = await EnsureAsync(cancellationToken);
        if (!s.IsVisible)
            return null;

        var href = WhatsAppLink.BuildWebUrl(s.Phone, s.PrefillMessage);
        if (href is null)
            return null;

        return new WhatsAppButtonDto
        {
            Href = href,
            Label = string.IsNullOrWhiteSpace(s.ButtonText) ? WhatsAppLink.DefaultButtonText : s.ButtonText,
            Position = WhatsAppLink.NormalizePosition(s.Position)
        };
    }

    private async Task<WhatsAppSettings> EnsureAsync(CancellationToken cancellationToken)
    {
        var existing = await _db.WhatsAppSettings.FirstOrDefaultAsync(cancellationToken);
        if (existing is not null)
            return existing;

        var shopPhone = await _db.ShopContactSettings
            .OrderBy(x => x.Id)
            .Select(x => x.Phone)
            .FirstOrDefaultAsync(cancellationToken);

        var phone = WhatsAppLink.TryNormalizePhone(shopPhone, out var digits) ? digits : string.Empty;
        existing = new WhatsAppSettings
        {
            IsVisible = phone.Length > 0,
            Phone = phone,
            ButtonText = WhatsAppLink.DefaultButtonText,
            Position = WhatsAppLink.PositionRight
        };
        _db.WhatsAppSettings.Add(existing);
        await _db.SaveChangesAsync(cancellationToken);
        return existing;
    }

    private static WhatsAppSettingsDto Map(WhatsAppSettings s) => new()
    {
        Id = s.Id,
        IsVisible = s.IsVisible,
        Phone = s.Phone,
        ButtonText = string.IsNullOrWhiteSpace(s.ButtonText) ? WhatsAppLink.DefaultButtonText : s.ButtonText,
        Position = WhatsAppLink.NormalizePosition(s.Position),
        PrefillMessage = s.PrefillMessage
    };
}
