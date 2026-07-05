using ClubEase.Application.Common.Models;
using ClubEase.Application.Features.Clubs;
using ClubEase.Application.Features.Clubs.Dtos;
using ClubEase.Application.Features.Events;
using ClubEase.Application.Features.Events.Dtos;
using ClubEase.Application.Features.Recruitment;
using ClubEase.Application.Features.Recruitment.Dtos;
using ClubEase.Application.Features.Registrations;
using ClubEase.Application.Features.Registrations.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClubEase.API.Controllers;

/// <summary>Guest (unauthenticated) endpoints for students.</summary>
[ApiController]
[Route("api/public")]
[Produces("application/json")]
[AllowAnonymous]
public class PublicController : ControllerBase
{
    private readonly IEventService _eventService;
    private readonly IRegistrationService _registrationService;
    private readonly IRecruitmentService _recruitmentService;
    private readonly IClubService _clubService;

    public PublicController(
        IEventService eventService,
        IRegistrationService registrationService,
        IRecruitmentService recruitmentService,
        IClubService clubService)
    {
        _eventService = eventService;
        _registrationService = registrationService;
        _recruitmentService = recruitmentService;
        _clubService = clubService;
    }

    /// <summary>Lists published events visible to students.</summary>
    [HttpGet("events")]
    public async Task<ActionResult<ApiResponse<PagedResult<PublicEventDto>>>> GetEvents([FromQuery] PaginationQuery query, CancellationToken ct)
    {
        var result = await _eventService.GetPublicEventsAsync(query, ct);
        return Ok(ApiResponse<PagedResult<PublicEventDto>>.Ok(result));
    }

    [HttpGet("events/{id:guid}")]
    public async Task<ActionResult<ApiResponse<PublicEventDto>>> GetEvent(Guid id, CancellationToken ct)
    {
        var result = await _eventService.GetPublicEventAsync(id, ct);
        return Ok(ApiResponse<PublicEventDto>.Ok(result));
    }

    /// <summary>Registers a guest student for an event.</summary>
    [HttpPost("events/{id:guid}/register")]
    public async Task<ActionResult<ApiResponse<EventRegistrationDto>>> Register(Guid id, CreateEventRegistrationRequest request, CancellationToken ct)
    {
        var result = await _registrationService.RegisterAsync(id, request, ct);
        return Ok(ApiResponse<EventRegistrationDto>.Ok(result, "Registration successful."));
    }

    /// <summary>Lists clubs currently open for recruitment.</summary>
    [HttpGet("clubs")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<ClubDto>>>> GetClubs(CancellationToken ct)
    {
        var result = await _clubService.GetPublicClubsAsync(ct);
        return Ok(ApiResponse<IReadOnlyList<ClubDto>>.Ok(result));
    }

    /// <summary>Submits a recruitment application to a club.</summary>
    [HttpPost("clubs/{clubId:guid}/apply")]
    public async Task<ActionResult<ApiResponse<RecruitmentApplicationDto>>> Apply(Guid clubId, CreateRecruitmentApplicationRequest request, CancellationToken ct)
    {
        var result = await _recruitmentService.ApplyAsync(clubId, request, ct);
        return Ok(ApiResponse<RecruitmentApplicationDto>.Ok(result, "Application submitted."));
    }
}
