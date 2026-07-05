using AutoMapper;
using AutoMapper.QueryableExtensions;
using ClubEase.Application.Common.Exceptions;
using ClubEase.Application.Common.Extensions;
using ClubEase.Application.Common.Interfaces;
using ClubEase.Application.Common.Models;
using ClubEase.Application.Features.Clubs.Dtos;
using ClubEase.Domain.Entities;
using ClubEase.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace ClubEase.Application.Features.Clubs;

public class ClubService : IClubService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public ClubService(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<PagedResult<ClubDto>> GetAllAsync(PaginationQuery query, CancellationToken ct = default)
    {
        var q = _uow.Clubs.Query();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim().ToLower();
            q = q.Where(c => c.Name.ToLower().Contains(term) || c.Category.ToLower().Contains(term));
        }

        return await q.OrderByDescending(c => c.CreatedAt)
            .ProjectTo<ClubDto>(_mapper.ConfigurationProvider)
            .ToPagedResultAsync(query.Page, query.PageSize, ct);
    }

    public async Task<ClubDto> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var dto = await _uow.Clubs.Query()
            .Where(c => c.Id == id)
            .ProjectTo<ClubDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(ct);

        return dto ?? throw new NotFoundException(nameof(Club), id);
    }

    public async Task<ClubDto> CreateAsync(CreateClubRequest request, CancellationToken ct = default)
    {
        if (await _uow.Clubs.AnyAsync(c => c.Name.ToLower() == request.Name.ToLower(), ct))
            throw new ConflictException($"A club named '{request.Name}' already exists.");

        var club = new Club
        {
            Name = request.Name.Trim(),
            Description = request.Description,
            Category = request.Category,
            Status = ClubStatus.PendingApproval
        };

        if (request.FacultyCoordinatorId is { } facultyId)
            club.FacultyCoordinatorId = await ValidateUserRoleAsync(facultyId, UserRole.FacultyCoordinator, ct);

        if (request.PresidentId is { } presidentId)
        {
            club.PresidentId = await ValidateUserRoleAsync(presidentId, UserRole.ClubPresident, ct);
            await LinkUserToClubAsync(presidentId, club.Id, ct);
        }

        await _uow.Clubs.AddAsync(club, ct);
        await _uow.SaveChangesAsync(ct);
        return await GetByIdAsync(club.Id, ct);
    }

    public async Task<ClubDto> UpdateAsync(Guid id, UpdateClubRequest request, CancellationToken ct = default)
    {
        var club = await GetTrackedAsync(id, ct);
        club.Name = request.Name.Trim();
        club.Description = request.Description;
        club.Category = request.Category;
        _uow.Clubs.Update(club);
        await _uow.SaveChangesAsync(ct);
        return await GetByIdAsync(id, ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var club = await GetTrackedAsync(id, ct);
        club.IsDeleted = true;
        _uow.Clubs.Update(club);
        await _uow.SaveChangesAsync(ct);
    }

    public async Task<ClubDto> AssignFacultyAsync(Guid id, AssignFacultyRequest request, CancellationToken ct = default)
    {
        var club = await GetTrackedAsync(id, ct);
        club.FacultyCoordinatorId = await ValidateUserRoleAsync(request.FacultyCoordinatorId, UserRole.FacultyCoordinator, ct);
        await LinkUserToClubAsync(request.FacultyCoordinatorId, club.Id, ct);
        _uow.Clubs.Update(club);
        await _uow.SaveChangesAsync(ct);
        return await GetByIdAsync(id, ct);
    }

    public async Task<ClubDto> AssignPresidentAsync(Guid id, AssignPresidentRequest request, CancellationToken ct = default)
    {
        var club = await GetTrackedAsync(id, ct);
        club.PresidentId = await ValidateUserRoleAsync(request.PresidentId, UserRole.ClubPresident, ct);
        await LinkUserToClubAsync(request.PresidentId, club.Id, ct);
        _uow.Clubs.Update(club);
        await _uow.SaveChangesAsync(ct);
        return await GetByIdAsync(id, ct);
    }

    public async Task<ClubDto> ApproveAsync(Guid id, CancellationToken ct = default)
    {
        var club = await GetTrackedAsync(id, ct);
        if (club.Status == ClubStatus.Approved)
            throw new ConflictException("Club is already approved.");

        club.Status = ClubStatus.Approved;
        club.RejectionReason = null;
        _uow.Clubs.Update(club);
        await _uow.SaveChangesAsync(ct);
        return await GetByIdAsync(id, ct);
    }

    public async Task<ClubDto> RejectAsync(Guid id, RejectClubRequest request, CancellationToken ct = default)
    {
        var club = await GetTrackedAsync(id, ct);
        club.Status = ClubStatus.Rejected;
        club.RejectionReason = request.Reason;
        _uow.Clubs.Update(club);
        await _uow.SaveChangesAsync(ct);
        return await GetByIdAsync(id, ct);
    }

    public async Task<IReadOnlyList<ClubDto>> GetPublicClubsAsync(CancellationToken ct = default)
    {
        return await _uow.Clubs.Query()
            .Where(c => c.Status == ClubStatus.Approved)
            .OrderBy(c => c.Name)
            .ProjectTo<ClubDto>(_mapper.ConfigurationProvider)
            .ToListAsync(ct);
    }

    private async Task<Club> GetTrackedAsync(Guid id, CancellationToken ct)
    {
        var club = await _uow.Clubs.Query(asNoTracking: false).FirstOrDefaultAsync(c => c.Id == id, ct);
        return club ?? throw new NotFoundException(nameof(Club), id);
    }

    private async Task<Guid> ValidateUserRoleAsync(Guid userId, UserRole role, CancellationToken ct)
    {
        var user = await _uow.Users.GetByIdAsync(userId, ct)
            ?? throw new NotFoundException(nameof(User), userId);

        if (user.Role != role)
            throw new ConflictException($"User '{user.FullName}' is not a {role}.");

        return userId;
    }

    private async Task LinkUserToClubAsync(Guid userId, Guid clubId, CancellationToken ct)
    {
        var user = await _uow.Users.Query(asNoTracking: false).FirstOrDefaultAsync(u => u.Id == userId, ct);
        if (user is not null)
        {
            user.ClubId = clubId;
            _uow.Users.Update(user);
        }
    }
}
