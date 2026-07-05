using ClubEase.Application.Features.Dashboard.Dtos;

namespace ClubEase.Application.Features.Dashboard;

public interface IDashboardService
{
    /// <summary>Returns metrics scoped to the authenticated user's role.</summary>
    Task<DashboardDto> GetAsync(CancellationToken ct = default);
}
