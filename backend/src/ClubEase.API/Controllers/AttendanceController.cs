using ClubEase.API.Common;
using ClubEase.Application.Common.Models;
using ClubEase.Application.Features.Attendance;
using ClubEase.Application.Features.Attendance.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClubEase.API.Controllers;

[ApiController]
[Route("api/attendance")]
[Produces("application/json")]
[Authorize(Roles = Roles.AnyAuthenticated)]
public class AttendanceController : ControllerBase
{
    private readonly IAttendanceService _attendanceService;

    public AttendanceController(IAttendanceService attendanceService) => _attendanceService = attendanceService;

    /// <summary>Club member checks in a registered student by scanning the event QR token.</summary>
    [HttpPost("check-in")]
    [Authorize(Roles = Roles.ClubMember + "," + Roles.ClubPresident)]
    public async Task<ActionResult<ApiResponse<AttendanceDto>>> CheckIn(CheckInRequest request, CancellationToken ct)
    {
        var result = await _attendanceService.CheckInAsync(request, ct);
        return Ok(ApiResponse<AttendanceDto>.Ok(result, "Attendance recorded."));
    }

    /// <summary>Attendance records for one of the caller's club events.</summary>
    [HttpGet("events/{eventId:guid}")]
    public async Task<ActionResult<ApiResponse<PagedResult<AttendanceDto>>>> GetForEvent(
        Guid eventId, [FromQuery] PaginationQuery query, CancellationToken ct)
    {
        var result = await _attendanceService.GetForEventAsync(eventId, query, ct);
        return Ok(ApiResponse<PagedResult<AttendanceDto>>.Ok(result));
    }
}
