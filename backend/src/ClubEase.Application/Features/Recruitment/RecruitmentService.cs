using AutoMapper;
using AutoMapper.QueryableExtensions;
using ClubEase.Application.Common.Exceptions;
using ClubEase.Application.Common.Extensions;
using ClubEase.Application.Common.Interfaces;
using ClubEase.Application.Common.Models;
using ClubEase.Application.Features.Recruitment.Dtos;
using ClubEase.Domain.Entities;
using ClubEase.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace ClubEase.Application.Features.Recruitment;

public class RecruitmentService : IRecruitmentService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;
    private readonly ICurrentUser _currentUser;

    public RecruitmentService(IUnitOfWork uow, IMapper mapper, ICurrentUser currentUser)
    {
        _uow = uow;
        _mapper = mapper;
        _currentUser = currentUser;
    }

    public async Task<RecruitmentApplicationDto> ApplyAsync(Guid clubId, CreateRecruitmentApplicationRequest request, CancellationToken ct = default)
    {
        var club = await _uow.Clubs.GetByIdAsync(clubId, ct)
            ?? throw new NotFoundException(nameof(Club), clubId);

        if (club.Status != ClubStatus.Approved)
            throw new ConflictException("This club is not currently open for recruitment.");

        var roll = request.RollNumber.Trim();
        if (await _uow.RecruitmentApplications.AnyAsync(a => a.ClubId == clubId && a.RollNumber == roll, ct))
            throw new ConflictException("You have already applied to this club.");

        var application = new RecruitmentApplication
        {
            ClubId = clubId,
            Name = request.Name.Trim(),
            RollNumber = roll,
            Branch = request.Branch,
            Year = request.Year,
            Email = request.Email.Trim().ToLower(),
            Phone = request.Phone,
            InterestedDomain = request.InterestedDomain,
            WhyJoin = request.WhyJoin,
            Status = ApplicationStatus.Pending
        };

        await _uow.RecruitmentApplications.AddAsync(application, ct);
        await _uow.SaveChangesAsync(ct);
        return await ProjectAsync(application.Id, ct);
    }

    public async Task<PagedResult<RecruitmentApplicationDto>> GetForClubAsync(Guid clubId, PaginationQuery query, CancellationToken ct = default)
    {
        EnsureClubScope(clubId);

        var q = _uow.RecruitmentApplications.Query().Where(a => a.ClubId == clubId);

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim().ToLower();
            q = q.Where(a => a.Name.ToLower().Contains(term) || a.RollNumber.ToLower().Contains(term));
        }

        return await q.OrderByDescending(a => a.CreatedAt)
            .ProjectTo<RecruitmentApplicationDto>(_mapper.ConfigurationProvider)
            .ToPagedResultAsync(query.Page, query.PageSize, ct);
    }

    public async Task<RecruitmentApplicationDto> UpdateStatusAsync(Guid id, UpdateApplicationStatusRequest request, CancellationToken ct = default)
    {
        var application = await _uow.RecruitmentApplications.Query(asNoTracking: false)
            .FirstOrDefaultAsync(a => a.Id == id, ct)
            ?? throw new NotFoundException(nameof(RecruitmentApplication), id);

        EnsureClubScope(application.ClubId);

        application.Status = request.Status;
        application.ReviewedById = _currentUser.UserId;
        _uow.RecruitmentApplications.Update(application);
        await _uow.SaveChangesAsync(ct);
        return await ProjectAsync(id, ct);
    }

    private async Task<RecruitmentApplicationDto> ProjectAsync(Guid id, CancellationToken ct)
    {
        var dto = await _uow.RecruitmentApplications.Query()
            .Where(a => a.Id == id)
            .ProjectTo<RecruitmentApplicationDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(ct);
        return dto ?? throw new NotFoundException(nameof(RecruitmentApplication), id);
    }

    private void EnsureClubScope(Guid clubId)
    {
        if (_currentUser.Role == UserRole.Director) return;
        if (_currentUser.ClubId != clubId)
            throw new ForbiddenException("This resource belongs to another club.");
    }
}
