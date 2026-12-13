using BMWraps.Business.DTOs;
using BMWraps.Entities.Concrete;

namespace BMWraps.Business.Abstract;

public interface IContactService
{
    Task<(bool Success, string? Error)> CreateAsync(ContactCreateDto dto, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ContactMessage>> GetAllAsync(CancellationToken cancellationToken = default);
    Task MarkReadAsync(int id, CancellationToken cancellationToken = default);
}
