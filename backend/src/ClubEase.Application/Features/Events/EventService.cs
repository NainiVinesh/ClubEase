using AutoMapper;
using AutoMapper.QueryableExtensions;
using ClubEase.Application.Common.Exceptions;
using ClubEase.Application.Common.Extensions;
using ClubEase.Application.Common.Interfaces;
using ClubEase.Application.Common.Models;
using ClubEase.Application.Features.Events.Dtos;
using ClubEase.Domain.Entities;
using ClubEase.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace ClubEase.Application.Features.Events;

public class EventService : IEventService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;
    private readonly ICurrentUser _currentUser;
    private readonly IQrCodeService _qr;

    public EventService(IUnitOfWork uow, IMapper mapper, ICurrentUser currentUser, IQrCodeService qr)
    {
        _uow = uow;
        _mapper = mapper;
        _currentUser = currentUser;
        _qr = qr;
    }

    public async Task<PagedResult<EventDto>> GetAllAsync(PaginationQuery query, EventStatus? status, CancellationToken ct = default)
    {
        var q = _uow.Events.Query();

        // Non-directors only see events belonging to their own club.
        if (_currentUser.Role != UserRole.Director)
        {
            var clubId = RequireClubId();
            q = q.Where(e => e.ClubId == clubId);
        }

        if (status is not null)
            q = q.Where(e => e.Status == status);

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim().ToLower();
            q = q.Where(e => e.Title.ToLower().Contains(term) || e.Category.ToLower().Contains(term));
        }

        return await q.OrderByDescending(e => e.CreatedAt)
            .ProjectTo<EventDto>(_mapper.ConfigurationProvider)
            .ToPagedResultAsync(query.Page, query.PageSize, ct);
    }

    public async Task<EventDto> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var ev = await GetTrackedAsync(id, ct);
        EnsureClubScope(ev.ClubId);
        return await ProjectAsync(id, ct);
    }

    public async Task<EventDto> CreateAsync(CreateEventRequest request, CancellationToken ct = default)
    {
        var clubId = RequireClubId();
        ValidateDates(request.StartDate, request.EndDate, request.RegistrationDeadline);

        var ev = new Event
        {
            Title = request.Title.Trim(),
            Description = request.Description,
            Category = request.Category,
            Venue = request.Venue,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            RegistrationDeadline = request.RegistrationDeadline,
            MaxParticipants = request.MaxParticipants,
            PosterImageUrl = request.PosterImageUrl,
            Status = EventStatus.Draft,
            ClubId = clubId,
            CreatedById = _currentUser.UserId!.Value
        };

        await _uow.Events.AddAsync(ev, ct);
        await _uow.SaveChangesAsync(ct);
        return await ProjectAsync(ev.Id, ct);
    }

    public async Task<EventDto> UpdateAsync(Guid id, UpdateEventRequest request, CancellationToken ct = default)
    {
        var ev = await GetTrackedAsync(id, ct);
        EnsureClubScope(ev.ClubId);

        if (ev.Status is EventStatus.Published or EventStatus.Completed)
            throw new ConflictException("Published or completed events cannot be edited.");

        ValidateDates(request.StartDate, request.EndDate, request.RegistrationDeadline);

        ev.Title = request.Title.Trim();
        ev.Description = request.Description;
        ev.Category = request.Category;
        ev.Venue = request.Venue;
        ev.StartDate = request.StartDate;
        ev.EndDate = request.EndDate;
        ev.RegistrationDeadline = request.RegistrationDeadline;
        ev.MaxParticipants = request.MaxParticipants;
        ev.PosterImageUrl = request.PosterImageUrl;

        _uow.Events.Update(ev);
        await _uow.SaveChangesAsync(ct);
        return await ProjectAsync(id, ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var ev = await GetTrackedAsync(id, ct);
        EnsureClubScope(ev.ClubId);
        ev.IsDeleted = true;
        _uow.Events.Update(ev);
        await _uow.SaveChangesAsync(ct);
    }

    public Task<EventDto> SubmitForApprovalAsync(Guid id, CancellationToken ct = default) =>
        TransitionAsync(id, from: new[] { EventStatus.Draft, EventStatus.Rejected }, to: EventStatus.PendingFacultyApproval,
            scopeToClub: true, clearRejection: true, ct: ct);

    public Task<EventDto> FacultyApproveAsync(Guid id, CancellationToken ct = default) =>
        TransitionAsync(id, from: new[] { EventStatus.PendingFacultyApproval }, to: EventStatus.PendingDirectorApproval,
            scopeToClub: true, ct: ct);

    public Task<EventDto> FacultyRejectAsync(Guid id, RejectEventRequest request, CancellationToken ct = default) =>
        TransitionAsync(id, from: new[] { EventStatus.PendingFacultyApproval }, to: EventStatus.Rejected,
            scopeToClub: true, rejectionReason: request.Reason, ct: ct);

    public Task<EventDto> DirectorApproveAsync(Guid id, CancellationToken ct = default) =>
        TransitionAsync(id, from: new[] { EventStatus.PendingDirectorApproval }, to: EventStatus.Published,
            scopeToClub: false, generateQr: true, ct: ct);

    public Task<EventDto> DirectorRejectAsync(Guid id, RejectEventRequest request, CancellationToken ct = default) =>
        TransitionAsync(id, from: new[] { EventStatus.PendingDirectorApproval }, to: EventStatus.Rejected,
            scopeToClub: false, rejectionReason: request.Reason, ct: ct);

    public Task<EventDto> CompleteAsync(Guid id, CancellationToken ct = default) =>
        TransitionAsync(id, from: new[] { EventStatus.Published }, to: EventStatus.Completed,
            scopeToClub: true, ct: ct);

    public async Task<EventQrDto> GetQrAsync(Guid id, CancellationToken ct = default)
    {
        var ev = await GetTrackedAsync(id, ct);
        EnsureClubScope(ev.ClubId);

        if (ev.QrToken is null)
            throw new ConflictException("QR code is only available after the event is published.");

        var image = _qr.GeneratePngDataUri(ev.QrToken.Value.ToString());
        return new EventQrDto(ev.Id, ev.Title, ev.QrToken.Value, image);
    }

    public async Task<PagedResult<PublicEventDto>> GetPublicEventsAsync(PaginationQuery query, CancellationToken ct = default)
    {
        var q = _uow.Events.Query().Where(e => e.Status == EventStatus.Published);

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim().ToLower();
            q = q.Where(e => e.Title.ToLower().Contains(term) || e.Category.ToLower().Contains(term));
        }

        return await q.OrderBy(e => e.StartDate)
            .ProjectTo<PublicEventDto>(_mapper.ConfigurationProvider)
            .ToPagedResultAsync(query.Page, query.PageSize, ct);
    }

    public async Task<PublicEventDto> GetPublicEventAsync(Guid id, CancellationToken ct = default)
    {
        var dto = await _uow.Events.Query()
            .Where(e => e.Id == id && e.Status == EventStatus.Published)
            .ProjectTo<PublicEventDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(ct);

        return dto ?? throw new NotFoundException(nameof(Event), id);
    }

    // --- helpers -------------------------------------------------------------

    private async Task<EventDto> TransitionAsync(
        Guid id,
        EventStatus[] from,
        EventStatus to,
        bool scopeToClub,
        bool generateQr = false,
        bool clearRejection = false,
        string? rejectionReason = null,
        CancellationToken ct = default)
    {
        var ev = await GetTrackedAsync(id, ct);
        if (scopeToClub) EnsureClubScope(ev.ClubId);

        if (!from.Contains(ev.Status))
            throw new ConflictException($"Cannot transition an event from '{ev.Status}' to '{to}'.");

        ev.Status = to;

        if (clearRejection) ev.RejectionReason = null;
        if (rejectionReason is not null) ev.RejectionReason = rejectionReason;
        if (generateQr) ev.QrToken ??= Guid.NewGuid();

        _uow.Events.Update(ev);
        await _uow.SaveChangesAsync(ct);
        return await ProjectAsync(id, ct);
    }

    private async Task<Event> GetTrackedAsync(Guid id, CancellationToken ct)
    {
        var ev = await _uow.Events.Query(asNoTracking: false).FirstOrDefaultAsync(e => e.Id == id, ct);
        return ev ?? throw new NotFoundException(nameof(Event), id);
    }

    private async Task<EventDto> ProjectAsync(Guid id, CancellationToken ct)
    {
        var dto = await _uow.Events.Query()
            .Where(e => e.Id == id)
            .ProjectTo<EventDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(ct);
        return dto ?? throw new NotFoundException(nameof(Event), id);
    }

    private Guid RequireClubId() =>
        _currentUser.ClubId ?? throw new ForbiddenException("You are not assigned to a club.");

    private void EnsureClubScope(Guid clubId)
    {
        if (_currentUser.Role == UserRole.Director) return;
        if (_currentUser.ClubId != clubId)
            throw new ForbiddenException("This resource belongs to another club.");
    }

    private static void ValidateDates(DateTime start, DateTime end, DateTime deadline)
    {
        if (end < start)
            throw new ConflictException("End date must be on or after the start date.");
        if (deadline > start)
            throw new ConflictException("Registration deadline must be before the event starts.");
    }
}
