using ClubEase.Application.Common.Interfaces;
using ClubEase.Domain.Entities;
using ClubEase.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace ClubEase.Infrastructure.Persistence;

/// <summary>Seeds baseline users, clubs and demo events for local development.</summary>
public static class DbSeeder
{
    // Stable identifiers keep seeding idempotent across restarts.
    private static readonly Guid DirectorId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private static readonly Guid FacultyId = Guid.Parse("22222222-2222-2222-2222-222222222222");
    private static readonly Guid PresidentId = Guid.Parse("33333333-3333-3333-3333-333333333333");
    private static readonly Guid MemberId = Guid.Parse("44444444-4444-4444-4444-444444444444");
    private static readonly Guid TechClubId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
    private static readonly Guid CultureClubId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");
    private static readonly Guid DemoEventId = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc");

    private const string DefaultPassword = "Password123!";

    public static async Task SeedAsync(ApplicationDbContext context, IPasswordHasher hasher, CancellationToken ct = default)
    {
        await context.Database.MigrateAsync(ct);

        if (await context.Users.AnyAsync(ct)) return;

        var hash = hasher.Hash(DefaultPassword);

        var director = new User { Id = DirectorId, FullName = "Diana Director", Email = "director@clubease.dev", PasswordHash = hash, Role = UserRole.Director };
        var faculty = new User { Id = FacultyId, FullName = "Frank Faculty", Email = "faculty@clubease.dev", PasswordHash = hash, Role = UserRole.FacultyCoordinator };
        var president = new User { Id = PresidentId, FullName = "Priya President", Email = "president@clubease.dev", PasswordHash = hash, Role = UserRole.ClubPresident };
        var member = new User { Id = MemberId, FullName = "Manu Member", Email = "member@clubease.dev", PasswordHash = hash, Role = UserRole.ClubMember };

        var techClub = new Club
        {
            Id = TechClubId,
            Name = "Tech Society",
            Description = "Hackathons, workshops and everything engineering.",
            Category = "Technology",
            Status = ClubStatus.Approved
        };

        var cultureClub = new Club
        {
            Id = CultureClubId,
            Name = "Cultural Committee",
            Description = "Music, dance, drama and the arts.",
            Category = "Cultural",
            Status = ClubStatus.PendingApproval
        };

        // Insert users and clubs first, then wire up the User <-> Club relationships
        // in a second pass to avoid a circular insert-ordering dependency.
        await context.Users.AddRangeAsync(new[] { director, faculty, president, member }, ct);
        await context.Clubs.AddRangeAsync(new[] { techClub, cultureClub }, ct);
        await context.SaveChangesAsync(ct);

        faculty.ClubId = TechClubId;
        president.ClubId = TechClubId;
        member.ClubId = TechClubId;
        techClub.FacultyCoordinatorId = FacultyId;
        techClub.PresidentId = PresidentId;
        await context.SaveChangesAsync(ct);

        var demoEvent = new Event
        {
            Id = DemoEventId,
            Title = "Intro to Clean Architecture",
            Description = "A hands-on workshop on building scalable .NET applications.",
            Category = "Workshop",
            Venue = "Auditorium A",
            StartDate = DateTime.UtcNow.AddDays(14),
            EndDate = DateTime.UtcNow.AddDays(14).AddHours(3),
            RegistrationDeadline = DateTime.UtcNow.AddDays(12),
            MaxParticipants = 100,
            Status = EventStatus.Published,
            QrToken = Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddddddd"),
            ClubId = TechClubId,
            CreatedById = PresidentId
        };

        await context.Events.AddAsync(demoEvent, ct);
        await context.SaveChangesAsync(ct);
    }
}
