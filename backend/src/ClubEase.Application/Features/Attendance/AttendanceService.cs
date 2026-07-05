using AutoMapper;
using AutoMapper.QueryableExtensions;
using ClubEase.Application.Common.Exceptions;
using ClubEase.Application.Common.Extensions;
using ClubEase.Application.Common.Interfaces;
using ClubEase.Application.Common.Models;
using ClubEase.Application.Features.Attendance.Dtos;
using ClubEase.Domain.Entities;
using ClubEase.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace ClubEase.Application.Features.Attendance;

public class AttendanceService : IAttendanceService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;
    private readonly ICurrentUser _currentUser;

    public AttendanceService(IUnitOfWork uow, IMapper mapper, ICurrentUser currentUser)
    {
        _uow = uow;
        _mapper = mapper;
        _currentUser = currentUser;
    }

    public async Task<AttendanceDto> CheckInAsync(CheckInRequest request, CancellationToken ct = default)
    {
        var ev = await _uow.Events.Query()
            .FirstOrDefaultAsync(e => e.QrToken == request.QrToken, ct)
            ?? throw new NotFoundException("No event matches the scanned QR code.");

        EnsureClubScope(ev.ClubId);

        if (ev.Status is not (EventStatus.Published or EventStatus.Completed))
            throw new ConflictException("Attendance can only be recorded for published events.");

        var roll = request.RollNumber.Trim();
        var registration = await _uow.EventRegistrations.Query()
            .FirstOrDefaultAsync(r => r.EventId == ev.Id && r.RollNumber == roll, ct)
            ?? throw new NotFoundException($"Roll number '{roll}' is not registered for this event.");

        if (await _uow.Attendances.AnyAsync(a => a.EventRegistrationId == registration.Id, ct))
            throw new ConflictException("This student has already been checked in.");

        var attendance = new Domain.Entities.Attendance
        {
            EventId = ev.Id,
            EventRegistrationId = registration.Id,
            MarkedById = _currentUser.UserId!.Value,
            ScannedAt = DateTime.UtcNow
        };

        await _uow.Attendances.AddAsync(attendance, ct);
        await _uow.SaveChangesAsync(ct);
        return await ProjectAsync(attendance.Id, ct);
    }

    public async Task<PagedResult<AttendanceDto>> GetForEventAsync(Guid eventId, PaginationQuery query, CancellationToken ct = default)
    {
        var ev = await _uow.Events.GetByIdAsync(eventId, ct)
            ?? throw new NotFoundException(nameof(Event), eventId);
        EnsureClubScope(ev.ClubId);

        return await _uow.Attendances.Query()
            .Where(a => a.EventId == eventId)
            .OrderByDescending(a => a.ScannedAt)
            .ProjectTo<AttendanceDto>(_mapper.ConfigurationProvider)
            .ToPagedResultAsync(query.Page, query.PageSize, ct);
    }

    private async Task<AttendanceDto> ProjectAsync(Guid id, CancellationToken ct)
    {
        var dto = await _uow.Attendances.Query()
            .Where(a => a.Id == id)
            .ProjectTo<AttendanceDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(ct);
        return dto ?? throw new NotFoundException(nameof(Domain.Entities.Attendance), id);
    }

    private void EnsureClubScope(Guid clubId)
    {
        if (_currentUser.Role == UserRole.Director) return;
        if (_currentUser.ClubId != clubId)
            throw new ForbiddenException("This resource belongs to another club.");
    }
}
