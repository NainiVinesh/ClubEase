using ClubEase.API.Common;
using ClubEase.Application.Common.Models;
using ClubEase.Application.Features.Clubs;
using ClubEase.Application.Features.Clubs.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClubEase.API.Controllers;

[ApiController]
[Route("api/clubs")]
[Produces("application/json")]
[Authorize(Roles = Roles.Director)]
public class ClubsController : ControllerBase
{
    private readonly IClubService _clubService;

    public ClubsController(IClubService clubService) => _clubService = clubService;

    /// <summary>Lists all clubs (paginated). Director only.</summary>
    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<ClubDto>>>> GetAll([FromQuery] PaginationQuery query, CancellationToken ct)
    {
        var result = await _clubService.GetAllAsync(query, ct);
        return Ok(ApiResponse<PagedResult<ClubDto>>.Ok(result));
    }

    [HttpGet("{id:guid}")]
    [Authorize(Roles = Roles.AnyAuthenticated)]
    public async Task<ActionResult<ApiResponse<ClubDto>>> GetById(Guid id, CancellationToken ct)
    {
        var result = await _clubService.GetByIdAsync(id, ct);
        return Ok(ApiResponse<ClubDto>.Ok(result));
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<ClubDto>>> Create(CreateClubRequest request, CancellationToken ct)
    {
        var result = await _clubService.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, ApiResponse<ClubDto>.Ok(result, "Club created."));
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ApiResponse<ClubDto>>> Update(Guid id, UpdateClubRequest request, CancellationToken ct)
    {
        var result = await _clubService.UpdateAsync(id, request, ct);
        return Ok(ApiResponse<ClubDto>.Ok(result, "Club updated."));
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<ApiResponse>> Delete(Guid id, CancellationToken ct)
    {
        await _clubService.DeleteAsync(id, ct);
        return Ok(ApiResponse.Ok("Club deleted."));
    }

    [HttpPost("{id:guid}/assign-faculty")]
    public async Task<ActionResult<ApiResponse<ClubDto>>> AssignFaculty(Guid id, AssignFacultyRequest request, CancellationToken ct)
    {
        var result = await _clubService.AssignFacultyAsync(id, request, ct);
        return Ok(ApiResponse<ClubDto>.Ok(result, "Faculty coordinator assigned."));
    }

    [HttpPost("{id:guid}/assign-president")]
    public async Task<ActionResult<ApiResponse<ClubDto>>> AssignPresident(Guid id, AssignPresidentRequest request, CancellationToken ct)
    {
        var result = await _clubService.AssignPresidentAsync(id, request, ct);
        return Ok(ApiResponse<ClubDto>.Ok(result, "President assigned."));
    }

    [HttpPost("{id:guid}/approve")]
    public async Task<ActionResult<ApiResponse<ClubDto>>> Approve(Guid id, CancellationToken ct)
    {
        var result = await _clubService.ApproveAsync(id, ct);
        return Ok(ApiResponse<ClubDto>.Ok(result, "Club approved."));
    }

    [HttpPost("{id:guid}/reject")]
    public async Task<ActionResult<ApiResponse<ClubDto>>> Reject(Guid id, RejectClubRequest request, CancellationToken ct)
    {
        var result = await _clubService.RejectAsync(id, request, ct);
        return Ok(ApiResponse<ClubDto>.Ok(result, "Club rejected."));
    }
}
