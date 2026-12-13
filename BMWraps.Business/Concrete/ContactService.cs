using BMWraps.Business.Abstract;
using BMWraps.Business.DTOs;
using BMWraps.DataAccess.Context;
using BMWraps.Entities.Concrete;
using BMWraps.Entities.Enums;
using Microsoft.EntityFrameworkCore;

namespace BMWraps.Business.Concrete;

public class ContactService : IContactService
{
    private readonly BmWrapsDbContext _db;
    private readonly INotificationService _notifications;
    private readonly IEmailService _email;

    public ContactService(BmWrapsDbContext db, INotificationService notifications, IEmailService email)
    {
        _db = db;
        _notifications = notifications;
        _email = email;
    }

    public async Task<(bool Success, string? Error)> CreateAsync(ContactCreateDto dto, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(dto.FullName) || string.IsNullOrWhiteSpace(dto.Email) ||
            string.IsNullOrWhiteSpace(dto.Subject) || string.IsNullOrWhiteSpace(dto.Message))
        {
            return (false, "Zorunlu alanları doldurun.");
        }

        var entity = new ContactMessage
        {
            FullName = dto.FullName.Trim(),
            Email = dto.Email.Trim(),
            Phone = string.IsNullOrWhiteSpace(dto.Phone) ? null : dto.Phone.Trim(),
            Subject = dto.Subject.Trim(),
            Message = dto.Message.Trim()
        };

        _db.ContactMessages.Add(entity);
        await _db.SaveChangesAsync(cancellationToken);

        await _notifications.CreateAsync(
            NotificationType.NewContactMessage,
            "Yeni iletişim mesajı",
            $"{entity.FullName}: {entity.Subject}",
            nameof(ContactMessage),
            entity.Id,
            cancellationToken);

        await _email.NotifyContactMessageAsync(
            entity.FullName,
            entity.Email,
            entity.Phone,
            entity.Subject,
            entity.Message,
            cancellationToken);

        return (true, null);
    }

    public async Task<IReadOnlyList<ContactMessage>> GetAllAsync(CancellationToken cancellationToken = default)
        => await _db.ContactMessages.AsNoTracking().OrderByDescending(x => x.CreatedAt).ToListAsync(cancellationToken);

    public async Task MarkReadAsync(int id, CancellationToken cancellationToken = default)
    {
        var msg = await _db.ContactMessages.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (msg is null) return;
        msg.IsRead = true;
        msg.ReadAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(cancellationToken);
    }
}
