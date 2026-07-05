using ClubEase.Application.Common.Interfaces;
using ClubEase.Domain.Entities;
using ClubEase.Infrastructure.Persistence.Repositories;

namespace ClubEase.Infrastructure.Persistence;

/// <summary>Coordinates repositories over a single <see cref="ApplicationDbContext"/>.</summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
        Users = new Repository<User>(context);
        Clubs = new Repository<Club>(context);
        Events = new Repository<Event>(context);
        EventRegistrations = new Repository<EventRegistration>(context);
        RecruitmentApplications = new Repository<RecruitmentApplication>(context);
        Attendances = new Repository<Attendance>(context);
        RefreshTokens = new Repository<RefreshToken>(context);
    }

    public IRepository<User> Users { get; }
    public IRepository<Club> Clubs { get; }
    public IRepository<Event> Events { get; }
    public IRepository<EventRegistration> EventRegistrations { get; }
    public IRepository<RecruitmentApplication> RecruitmentApplications { get; }
    public IRepository<Attendance> Attendances { get; }
    public IRepository<RefreshToken> RefreshTokens { get; }

    public Task<int> SaveChangesAsync(CancellationToken ct = default) => _context.SaveChangesAsync(ct);
}
