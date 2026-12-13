using BMWraps.Business.Abstract;
using BMWraps.Business.DTOs;
using BMWraps.DataAccess.Context;
using BMWraps.Entities.Concrete;
using BMWraps.Entities.Enums;
using Microsoft.EntityFrameworkCore;

namespace BMWraps.Business.Concrete;

public class AppointmentService : IAppointmentService
{
    private readonly BmWrapsDbContext _db;
    private readonly INotificationService _notifications;

    public AppointmentService(BmWrapsDbContext db, INotificationService notifications)
    {
        _db = db;
        _notifications = notifications;
    }

    public async Task<(bool Success, string? Error, int? Id)> CreateAsync(AppointmentCreateDto dto, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(dto.CustomerName) || string.IsNullOrWhiteSpace(dto.CustomerEmail) ||
            string.IsNullOrWhiteSpace(dto.CustomerPhone))
        {
            return (false, "Zorunlu alanları doldurun.", null);
        }

        if (dto.PreferredDate.Date < DateTime.UtcNow.Date)
        {
            return (false, "Geçmiş bir tarih seçilemez.", null);
        }

        if (dto.QuoteId is > 0)
        {
            var exists = await _db.Quotes.AnyAsync(x => x.Id == dto.QuoteId, cancellationToken);
            if (!exists) return (false, "İlgili teklif bulunamadı.", null);
        }

        var entity = new AppointmentRequest
        {
            QuoteId = dto.QuoteId > 0 ? dto.QuoteId : null,
            CustomerName = dto.CustomerName.Trim(),
            CustomerEmail = dto.CustomerEmail.Trim(),
            CustomerPhone = dto.CustomerPhone.Trim(),
            PreferredDate = dto.PreferredDate,
            PreferredTimeSlot = dto.PreferredTimeSlot,
            Message = dto.Message,
            Status = AppointmentStatus.Pending
        };

        _db.AppointmentRequests.Add(entity);
        await _db.SaveChangesAsync(cancellationToken);

        await _notifications.CreateAsync(
            NotificationType.NewAppointment,
            "Yeni randevu talebi",
            $"{entity.CustomerName} - {entity.PreferredDate:dd.MM.yyyy}",
            nameof(AppointmentRequest),
            entity.Id,
            cancellationToken);

        return (true, null, entity.Id);
    }

    public async Task<IReadOnlyList<AppointmentRequest>> GetAllAsync(CancellationToken cancellationToken = default)
        => await _db.AppointmentRequests.AsNoTracking()
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync(cancellationToken);

    public async Task UpdateStatusAsync(int id, AppointmentStatus status, string? adminNotes, CancellationToken cancellationToken = default)
    {
        var entity = await _db.AppointmentRequests.FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
            ?? throw new InvalidOperationException("Randevu bulunamadı.");
        entity.Status = status;
        if (adminNotes is not null) entity.AdminNotes = adminNotes;
        await _db.SaveChangesAsync(cancellationToken);
    }
}
