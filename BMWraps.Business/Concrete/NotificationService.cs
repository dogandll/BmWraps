using BMWraps.Business.Abstract;
using BMWraps.Business.DTOs;
using BMWraps.DataAccess.Context;
using BMWraps.Entities.Concrete;
using BMWraps.Entities.Enums;
using Microsoft.EntityFrameworkCore;

namespace BMWraps.Business.Concrete;

public class NotificationService : INotificationService
{
    private readonly BmWrapsDbContext _db;

    public NotificationService(BmWrapsDbContext db) => _db = db;

    public async Task CreateAsync(NotificationType type, string title, string message, string? relatedEntityType = null, int? relatedEntityId = null, CancellationToken cancellationToken = default)
    {
        _db.Notifications.Add(new Notification
        {
            Type = type,
            Title = title,
            Message = message,
            RelatedEntityType = relatedEntityType,
            RelatedEntityId = relatedEntityId
        });
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<NotificationDto>> GetUnreadAsync(int take = 20, CancellationToken cancellationToken = default)
    {
        return await _db.Notifications.AsNoTracking()
            .Where(x => !x.IsRead)
            .OrderByDescending(x => x.CreatedAt)
            .Take(take)
            .Select(x => new NotificationDto
            {
                Id = x.Id,
                Type = x.Type.ToString(),
                Title = x.Title,
                Message = x.Message,
                IsRead = x.IsRead,
                CreatedAt = x.CreatedAt,
                RelatedEntityType = x.RelatedEntityType,
                RelatedEntityId = x.RelatedEntityId
            })
            .ToListAsync(cancellationToken);
    }

    public async Task MarkReadAsync(int id, CancellationToken cancellationToken = default)
    {
        var n = await _db.Notifications.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (n is null) return;
        n.IsRead = true;
        n.ReadAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task MarkAllReadAsync(CancellationToken cancellationToken = default)
    {
        var list = await _db.Notifications.Where(x => !x.IsRead).ToListAsync(cancellationToken);
        var now = DateTime.UtcNow;
        foreach (var n in list)
        {
            n.IsRead = true;
            n.ReadAt = now;
        }
        await _db.SaveChangesAsync(cancellationToken);
    }

    public Task<int> GetUnreadCountAsync(CancellationToken cancellationToken = default)
        => _db.Notifications.AsNoTracking().CountAsync(x => !x.IsRead, cancellationToken);
}
