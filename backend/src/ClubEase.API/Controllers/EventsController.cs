using ClubEase.API.Common;
using ClubEase.Application.Common.Models;
using ClubEase.Application.Features.Events;
using ClubEase.Application.Features.Events.Dtos;
using ClubEase.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClubEase.API.Controllers;

[ApiController]
[Route("api/events")]
[Produces("application/json")]
[Authorize(Roles = Roles.AnyAuthenticated)]
public class EventsController : ControllerBase
{
    private readonly IEventService _eventService;

    public EventsController(IEventService eventService) => _eventService = eventService;

    /// <summary>Role-scoped list of events (paginated, optionally filtered by status).</summary>
    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<EventDto>>>> GetAll(
        [FromQuery] PaginationQuery query, [FromQuery] EventStatus? status, CancellationToken ct)
    {
        var result = await _eventService.GetAllAsync(query, status, ct);
        return Ok(ApiResponse<PagedResult<EventDto>>.Ok(result));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApiResponse<EventDto>>> GetById(Guid id, CancellationToken ct)
    {
        var result = await _eventService.GetByIdAsync(id, ct);
        return Ok(ApiResponse<EventDto>.Ok(result));
    }

    [HttpPost]
    [Authorize(Roles = Roles.ClubPresident)]
    public async Task<ActionResult<ApiResponse<EventDto>>> Create(CreateEventRequest request, CancellationToken ct)
    {
        var result = await _eventService.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, ApiResponse<EventDto>.Ok(result, "Event created."));
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = Roles.ClubPresident)]
    public async Task<ActionResult<ApiResponse<EventDto>>> Update(Guid id, UpdateEventRequest request, CancellationToken ct)
    {
        var result = await _eventService.UpdateAsync(id, request, ct);
        return Ok(ApiResponse<EventDto>.Ok(result, "Event updated."));
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = Roles.ClubPresident)]
    public async Task<ActionResult<ApiResponse>> Delete(Guid id, CancellationToken ct)
    {
        await _eventService.DeleteAsync(id, ct);
        return Ok(ApiResponse.Ok("Event deleted."));
    }

    /// <summary>President submits a draft event for faculty approval.</summary>
    [HttpPost("{id:guid}/submit")]
    [Authorize(Roles = Roles.ClubPresident)]
    public async Task<ActionResult<ApiResponse<EventDto>>> Submit(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<EventDto>.Ok(await _eventService.SubmitForApprovalAsync(id, ct), "Submitted for faculty approval."));

    [HttpPost("{id:guid}/faculty-approve")]
    [Authorize(Roles = Roles.FacultyCoordinator)]
    public async Task<ActionResult<ApiResponse<EventDto>>> FacultyApprove(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<EventDto>.Ok(await _eventService.FacultyApproveAsync(id, ct), "Forwarded to director for approval."));

    [HttpPost("{id:guid}/faculty-reject")]
    [Authorize(Roles = Roles.FacultyCoordinator)]
    public async Task<ActionResult<ApiResponse<EventDto>>> FacultyReject(Guid id, RejectEventRequest request, CancellationToken ct) =>
        Ok(ApiResponse<EventDto>.Ok(await _eventService.FacultyRejectAsync(id, request, ct), "Event rejected."));

    [HttpPost("{id:guid}/director-approve")]
    [Authorize(Roles = Roles.Director)]
    public async Task<ActionResult<ApiResponse<EventDto>>> DirectorApprove(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<EventDto>.Ok(await _eventService.DirectorApproveAsync(id, ct), "Event published."));

    [HttpPost("{id:guid}/director-reject")]
    [Authorize(Roles = Roles.Director)]
    public async Task<ActionResult<ApiResponse<EventDto>>> DirectorReject(Guid id, RejectEventRequest request, CancellationToken ct) =>
        Ok(ApiResponse<EventDto>.Ok(await _eventService.DirectorRejectAsync(id, request, ct), "Event rejected."));

    [HttpPost("{id:guid}/complete")]
    [Authorize(Roles = Roles.Director + "," + Roles.ClubPresident)]
    public async Task<ActionResult<ApiResponse<EventDto>>> Complete(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<EventDto>.Ok(await _eventService.CompleteAsync(id, ct), "Event marked as completed."));

    /// <summary>Returns the event QR code (available once published).</summary>
    [HttpGet("{id:guid}/qr")]
    public async Task<ActionResult<ApiResponse<EventQrDto>>> GetQr(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<EventQrDto>.Ok(await _eventService.GetQrAsync(id, ct)));
}
