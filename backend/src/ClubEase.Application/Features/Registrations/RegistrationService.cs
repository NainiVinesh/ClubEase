using AutoMapper;
using AutoMapper.QueryableExtensions;
using ClubEase.Application.Common.Exceptions;
using ClubEase.Application.Common.Extensions;
using ClubEase.Application.Common.Interfaces;
using ClubEase.Application.Common.Models;
using ClubEase.Application.Features.Registrations.Dtos;
using ClubEase.Domain.Entities;
using ClubEase.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace ClubEase.Application.Features.Registrations;

public class RegistrationService : IRegistrationService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;
    private readonly ICurrentUser _currentUser;

    public RegistrationService(IUnitOfWork uow, IMapper mapper, ICurrentUser currentUser)
    {
        _uow = uow;
        _mapper = mapper;
        _currentUser = currentUser;
    }

    public async Task<EventRegistrationDto> RegisterAsync(Guid eventId, CreateEventRegistrationRequest request, CancellationToken ct = default)
    {
        var ev = await _uow.Events.GetByIdAsync(eventId, ct)
            ?? throw new NotFoundException(nameof(Event), eventId);

        if (ev.Status != EventStatus.Published)
            throw new ConflictException("Registration is only open for published events.");

        if (DateTime.UtcNow > ev.RegistrationDeadline)
            throw new ConflictException("The registration deadline has passed.");

        var roll = request.RollNumber.Trim();
        if (await _uow.EventRegistrations.AnyAsync(r => r.EventId == eventId && r.RollNumber == roll, ct))
            throw new ConflictException("This roll number is already registered for the event.");

        var currentCount = await _uow.EventRegistrations.Query().CountAsync(r => r.EventId == eventId, ct);
        if (currentCount >= ev.MaxParticipants)
            throw new ConflictException("This event has reached its maximum number of participants.");

        var registration = new EventRegistration
        {
            EventId = eventId,
            Name = request.Name.Trim(),
            RollNumber = roll,
            Branch = request.Branch,
            Year = request.Year,
            Email = request.Email.Trim().ToLower(),
            Phone = request.Phone
        };

        await _uow.EventRegistrations.AddAsync(registration, ct);
        await _uow.SaveChangesAsync(ct);
        return await ProjectAsync(registration.Id, ct);
    }

    public async Task<PagedResult<EventRegistrationDto>> GetForEventAsync(Guid eventId, PaginationQuery query, CancellationToken ct = default)
    {
        var ev = await _uow.Events.GetByIdAsync(eventId, ct)
            ?? throw new NotFoundException(nameof(Event), eventId);
        EnsureClubScope(ev.ClubId);

        var q = _uow.EventRegistrations.Query().Where(r => r.EventId == eventId);

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim().ToLower();
            q = q.Where(r => r.Name.ToLower().Contains(term) || r.RollNumber.ToLower().Contains(term));
        }

        return await q.OrderByDescending(r => r.CreatedAt)
            .ProjectTo<EventRegistrationDto>(_mapper.ConfigurationProvider)
            .ToPagedResultAsync(query.Page, query.PageSize, ct);
    }

    private async Task<EventRegistrationDto> ProjectAsync(Guid id, CancellationToken ct)
    {
        var dto = await _uow.EventRegistrations.Query()
            .Where(r => r.Id == id)
            .ProjectTo<EventRegistrationDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(ct);
        return dto ?? throw new NotFoundException(nameof(EventRegistration), id);
    }

    private void EnsureClubScope(Guid clubId)
    {
        if (_currentUser.Role == UserRole.Director) return;
        if (_currentUser.ClubId != clubId)
            throw new ForbiddenException("This resource belongs to another club.");
    }
}
