using BMWraps.Business.DTOs;

namespace BMWraps.Business.Abstract;

public interface IScheduleService
{
    Task<WorkingHoursDto> GetWorkingHoursAsync(CancellationToken cancellationToken = default);
    Task<(bool Success, string? Error)> UpdateWorkingHoursAsync(WorkingHoursDto dto, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<DayScheduleDto>> GetPublicCalendarAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<DayScheduleDto>> GetAdminDayOptionsAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AdminSlotRowDto>> GetAdminSlotsForDateAsync(DateTime date, CancellationToken cancellationToken = default);
    Task<bool> IsSlotAvailableAsync(DateTime date, string timeSlot, CancellationToken cancellationToken = default);
    Task<(bool Success, string? Error)> BlockSlotAsync(DateTime date, string timeSlot, string? reason, CancellationToken cancellationToken = default);
    Task<(bool Success, string? Error)> UnblockSlotAsync(DateTime date, string timeSlot, CancellationToken cancellationToken = default);
    Task<(bool Success, string? Error)> BookSlotAsync(DateTime date, string timeSlot, int quoteId, CancellationToken cancellationToken = default);
}
