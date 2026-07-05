using ClubEase.API.Common;
using ClubEase.Application.Common.Models;
using ClubEase.Application.Features.Registrations;
using ClubEase.Application.Features.Registrations.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClubEase.API.Controllers;

[ApiController]
[Route("api/events/{eventId:guid}/registrations")]
[Produces("application/json")]
[Authorize(Roles = Roles.AnyAuthenticated)]
public class RegistrationsController : ControllerBase
{
    private readonly IRegistrationService _registrationService;

    public RegistrationsController(IRegistrationService registrationService) => _registrationService = registrationService;

    /// <summary>Lists registrations for one of the caller's club events.</summary>
    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<EventRegistrationDto>>>> GetForEvent(
        Guid eventId, [FromQuery] PaginationQuery query, CancellationToken ct)
    {
        var result = await _registrationService.GetForEventAsync(eventId, query, ct);
        return Ok(ApiResponse<PagedResult<EventRegistrationDto>>.Ok(result));
    }
}
