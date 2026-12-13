using BMWraps.Business.DTOs;
using BMWraps.Entities.Concrete;
using BMWraps.Entities.Enums;

namespace BMWraps.Business.Abstract;

public interface IAppointmentService
{
    Task<(bool Success, string? Error, int? Id)> CreateAsync(AppointmentCreateDto dto, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AppointmentRequest>> GetAllAsync(CancellationToken cancellationToken = default);
    Task UpdateStatusAsync(int id, AppointmentStatus status, string? adminNotes, CancellationToken cancellationToken = default);
}
