using ClubEase.API.Common;
using ClubEase.Application.Common.Models;
using ClubEase.Application.Features.Recruitment;
using ClubEase.Application.Features.Recruitment.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClubEase.API.Controllers;

[ApiController]
[Route("api/recruitment")]
[Produces("application/json")]
public class RecruitmentController : ControllerBase
{
    private readonly IRecruitmentService _recruitmentService;

    public RecruitmentController(IRecruitmentService recruitmentService) => _recruitmentService = recruitmentService;

    /// <summary>Applications submitted to a club (President/Faculty of that club, or Director).</summary>
    [HttpGet("clubs/{clubId:guid}/applications")]
    [Authorize(Roles = Roles.ClubStaff)]
    public async Task<ActionResult<ApiResponse<PagedResult<RecruitmentApplicationDto>>>> GetForClub(
        Guid clubId, [FromQuery] PaginationQuery query, CancellationToken ct)
    {
        var result = await _recruitmentService.GetForClubAsync(clubId, query, ct);
        return Ok(ApiResponse<PagedResult<RecruitmentApplicationDto>>.Ok(result));
    }

    /// <summary>President updates the status of an application.</summary>
    [HttpPut("applications/{id:guid}/status")]
    [Authorize(Roles = Roles.ClubPresident)]
    public async Task<ActionResult<ApiResponse<RecruitmentApplicationDto>>> UpdateStatus(
        Guid id, UpdateApplicationStatusRequest request, CancellationToken ct)
    {
        var result = await _recruitmentService.UpdateStatusAsync(id, request, ct);
        return Ok(ApiResponse<RecruitmentApplicationDto>.Ok(result, "Application updated."));
    }
}
