using ClubEase.Domain.Entities;

namespace ClubEase.Application.Common.Interfaces;

/// <summary>
/// Coordinates repositories over a single transactional context.
/// </summary>
public interface IUnitOfWork
{
    IRepository<User> Users { get; }
    IRepository<Club> Clubs { get; }
    IRepository<Event> Events { get; }
    IRepository<EventRegistration> EventRegistrations { get; }
    IRepository<RecruitmentApplication> RecruitmentApplications { get; }
    IRepository<Attendance> Attendances { get; }
    IRepository<RefreshToken> RefreshTokens { get; }

    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
