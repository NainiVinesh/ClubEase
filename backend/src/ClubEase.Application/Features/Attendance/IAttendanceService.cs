using ClubEase.Application.Common.Models;
using ClubEase.Application.Features.Attendance.Dtos;

namespace ClubEase.Application.Features.Attendance;

public interface IAttendanceService
{
    /// <summary>Club member checks in a registered student via the event QR token.</summary>
    Task<AttendanceDto> CheckInAsync(CheckInRequest request, CancellationToken ct = default);

    Task<PagedResult<AttendanceDto>> GetForEventAsync(Guid eventId, PaginationQuery query, CancellationToken ct = default);
}
