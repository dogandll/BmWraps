using BMWraps.Business.DTOs;
using BMWraps.Entities.Enums;

namespace BMWraps.Business.Abstract;

public interface INotificationService
{
    Task CreateAsync(NotificationType type, string title, string message, string? relatedEntityType = null, int? relatedEntityId = null, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<NotificationDto>> GetUnreadAsync(int take = 20, CancellationToken cancellationToken = default);
    Task MarkReadAsync(int id, CancellationToken cancellationToken = default);
    Task MarkAllReadAsync(CancellationToken cancellationToken = default);
    Task<int> GetUnreadCountAsync(CancellationToken cancellationToken = default);
}
