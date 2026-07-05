using ClubEase.Application.Common.Models;
using ClubEase.Application.Features.Clubs.Dtos;

namespace ClubEase.Application.Features.Clubs;

public interface IClubService
{
    Task<PagedResult<ClubDto>> GetAllAsync(PaginationQuery query, CancellationToken ct = default);
    Task<ClubDto> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<ClubDto> CreateAsync(CreateClubRequest request, CancellationToken ct = default);
    Task<ClubDto> UpdateAsync(Guid id, UpdateClubRequest request, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
    Task<ClubDto> AssignFacultyAsync(Guid id, AssignFacultyRequest request, CancellationToken ct = default);
    Task<ClubDto> AssignPresidentAsync(Guid id, AssignPresidentRequest request, CancellationToken ct = default);
    Task<ClubDto> ApproveAsync(Guid id, CancellationToken ct = default);
    Task<ClubDto> RejectAsync(Guid id, RejectClubRequest request, CancellationToken ct = default);

    /// <summary>Approved clubs exposed publicly (e.g. for recruitment).</summary>
    Task<IReadOnlyList<ClubDto>> GetPublicClubsAsync(CancellationToken ct = default);
}
