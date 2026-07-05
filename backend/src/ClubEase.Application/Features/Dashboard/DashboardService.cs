using ClubEase.Application.Common.Exceptions;
using ClubEase.Application.Common.Interfaces;
using ClubEase.Application.Features.Dashboard.Dtos;
using ClubEase.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace ClubEase.Application.Features.Dashboard;

public class DashboardService : IDashboardService
{
    private readonly IUnitOfWork _uow;
    private readonly ICurrentUser _currentUser;

    public DashboardService(IUnitOfWork uow, ICurrentUser currentUser)
    {
        _uow = uow;
        _currentUser = currentUser;
    }

    public Task<DashboardDto> GetAsync(CancellationToken ct = default) => _currentUser.Role switch
    {
        UserRole.Director => DirectorAsync(ct),
        UserRole.FacultyCoordinator => ClubScopedAsync("Faculty Coordinator", ct),
        UserRole.ClubPresident => ClubScopedAsync("Club President", ct),
        UserRole.ClubMember => MemberAsync(ct),
        _ => throw new ForbiddenException("Unknown role.")
    };

    private async Task<DashboardDto> DirectorAsync(CancellationToken ct)
    {
        var clubs = _uow.Clubs.Query();
        var events = _uow.Events.Query();

        var stats = new List<StatCard>
        {
            new("Total Clubs", await clubs.CountAsync(ct)),
            new("Pending Club Requests", await clubs.CountAsync(c => c.Status == ClubStatus.PendingApproval, ct)),
            new("Total Events", await events.CountAsync(ct)),
            new("Awaiting Director Approval", await events.CountAsync(e => e.Status == EventStatus.PendingDirectorApproval, ct)),
            new("Published Events", await events.CountAsync(e => e.Status == EventStatus.Published, ct)),
            new("Total Registrations", await _uow.EventRegistrations.Query().CountAsync(ct))
        };

        var byStatus = await EventsByStatusAsync(events, ct);
        var byClub = await _uow.EventRegistrations.Query()
            .GroupBy(r => r.Event.Club.Name)
            .Select(g => new ChartPoint(g.Key, g.Count()))
            .ToListAsync(ct);

        return new DashboardDto("Director", stats, byStatus, byClub);
    }

    private async Task<DashboardDto> ClubScopedAsync(string role, CancellationToken ct)
    {
        var clubId = RequireClubId();
        var events = _uow.Events.Query().Where(e => e.ClubId == clubId);

        var stats = new List<StatCard>
        {
            new("Club Events", await events.CountAsync(ct)),
            new("Pending Faculty Review", await events.CountAsync(e => e.Status == EventStatus.PendingFacultyApproval, ct)),
            new("Published Events", await events.CountAsync(e => e.Status == EventStatus.Published, ct)),
            new("Recruitment Applications", await _uow.RecruitmentApplications.Query().CountAsync(a => a.ClubId == clubId, ct)),
            new("Pending Applications", await _uow.RecruitmentApplications.Query().CountAsync(a => a.ClubId == clubId && a.Status == ApplicationStatus.Pending, ct)),
            new("Total Registrations", await _uow.EventRegistrations.Query().CountAsync(r => r.Event.ClubId == clubId, ct))
        };

        var byStatus = await EventsByStatusAsync(events, ct);
        return new DashboardDto(role, stats, byStatus, Array.Empty<ChartPoint>());
    }

    private async Task<DashboardDto> MemberAsync(CancellationToken ct)
    {
        var clubId = RequireClubId();
        var events = _uow.Events.Query().Where(e => e.ClubId == clubId);

        var stats = new List<StatCard>
        {
            new("Published Events", await events.CountAsync(e => e.Status == EventStatus.Published, ct)),
            new("Upcoming Events", await events.CountAsync(e => e.Status == EventStatus.Published && e.StartDate > DateTime.UtcNow, ct)),
            new("Completed Events", await events.CountAsync(e => e.Status == EventStatus.Completed, ct)),
            new("Check-ins Recorded", await _uow.Attendances.Query().CountAsync(a => a.MarkedById == _currentUser.UserId, ct))
        };

        var byStatus = await EventsByStatusAsync(events, ct);
        return new DashboardDto("Club Member", stats, byStatus, Array.Empty<ChartPoint>());
    }

    private static async Task<List<ChartPoint>> EventsByStatusAsync(IQueryable<Domain.Entities.Event> events, CancellationToken ct)
    {
        var grouped = await events
            .GroupBy(e => e.Status)
            .Select(g => new { g.Key, Count = g.Count() })
            .ToListAsync(ct);

        return grouped.Select(g => new ChartPoint(g.Key.ToString(), g.Count)).ToList();
    }

    private Guid RequireClubId() =>
        _currentUser.ClubId ?? throw new ForbiddenException("You are not assigned to a club.");
}
