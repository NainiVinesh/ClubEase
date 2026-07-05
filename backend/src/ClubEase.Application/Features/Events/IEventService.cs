using ClubEase.Application.Common.Models;
using ClubEase.Application.Features.Events.Dtos;
using ClubEase.Domain.Enums;

namespace ClubEase.Application.Features.Events;

public interface IEventService
{
    /// <summary>Role-scoped listing (Director sees all; Faculty/President/Member see their club).</summary>
    Task<PagedResult<EventDto>> GetAllAsync(PaginationQuery query, EventStatus? status, CancellationToken ct = default);
    Task<EventDto> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<EventDto> CreateAsync(CreateEventRequest request, CancellationToken ct = default);
    Task<EventDto> UpdateAsync(Guid id, UpdateEventRequest request, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);

    Task<EventDto> SubmitForApprovalAsync(Guid id, CancellationToken ct = default);
    Task<EventDto> FacultyApproveAsync(Guid id, CancellationToken ct = default);
    Task<EventDto> FacultyRejectAsync(Guid id, RejectEventRequest request, CancellationToken ct = default);
    Task<EventDto> DirectorApproveAsync(Guid id, CancellationToken ct = default);
    Task<EventDto> DirectorRejectAsync(Guid id, RejectEventRequest request, CancellationToken ct = default);
    Task<EventDto> CompleteAsync(Guid id, CancellationToken ct = default);

    Task<EventQrDto> GetQrAsync(Guid id, CancellationToken ct = default);

    // Public (guest students)
    Task<PagedResult<PublicEventDto>> GetPublicEventsAsync(PaginationQuery query, CancellationToken ct = default);
    Task<PublicEventDto> GetPublicEventAsync(Guid id, CancellationToken ct = default);
}
