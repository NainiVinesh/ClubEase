using ClubEase.Application.Common.Models;
using ClubEase.Application.Features.Recruitment.Dtos;

namespace ClubEase.Application.Features.Recruitment;

public interface IRecruitmentService
{
    /// <summary>Public: a guest student applies to a club's recruitment drive.</summary>
    Task<RecruitmentApplicationDto> ApplyAsync(Guid clubId, CreateRecruitmentApplicationRequest request, CancellationToken ct = default);

    /// <summary>President/Faculty: applications for the caller's club.</summary>
    Task<PagedResult<RecruitmentApplicationDto>> GetForClubAsync(Guid clubId, PaginationQuery query, CancellationToken ct = default);

    Task<RecruitmentApplicationDto> UpdateStatusAsync(Guid id, UpdateApplicationStatusRequest request, CancellationToken ct = default);
}
