using ClubEase.Application.Common.Models;
using ClubEase.Application.Features.Registrations.Dtos;

namespace ClubEase.Application.Features.Registrations;

public interface IRegistrationService
{
    /// <summary>Public: a guest student registers for a published event.</summary>
    Task<EventRegistrationDto> RegisterAsync(Guid eventId, CreateEventRegistrationRequest request, CancellationToken ct = default);

    /// <summary>Club staff: registrations for one of their events.</summary>
    Task<PagedResult<EventRegistrationDto>> GetForEventAsync(Guid eventId, PaginationQuery query, CancellationToken ct = default);
}
