using ClubEase.API.Common;
using ClubEase.Application.Common.Models;
using ClubEase.Application.Features.Dashboard;
using ClubEase.Application.Features.Dashboard.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClubEase.API.Controllers;

[ApiController]
[Route("api/dashboard")]
[Produces("application/json")]
[Authorize(Roles = Roles.AnyAuthenticated)]
public class DashboardController : ControllerBase
{
    private readonly IDashboardService _dashboardService;

    public DashboardController(IDashboardService dashboardService) => _dashboardService = dashboardService;

    /// <summary>Returns dashboard metrics scoped to the authenticated user's role.</summary>
    [HttpGet]
    public async Task<ActionResult<ApiResponse<DashboardDto>>> Get(CancellationToken ct)
    {
        var result = await _dashboardService.GetAsync(ct);
        return Ok(ApiResponse<DashboardDto>.Ok(result));
    }
}
