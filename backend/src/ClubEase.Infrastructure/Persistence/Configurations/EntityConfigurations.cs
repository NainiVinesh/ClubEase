using ClubEase.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClubEase.Infrastructure.Persistence.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasQueryFilter(u => !u.IsDeleted);
        builder.Property(u => u.FullName).HasMaxLength(150).IsRequired();
        builder.Property(u => u.Email).HasMaxLength(256).IsRequired();
        builder.Property(u => u.PasswordHash).IsRequired();
        builder.Property(u => u.Role).HasConversion<string>().HasMaxLength(50);
        builder.HasIndex(u => u.Email).IsUnique();

        builder.HasOne(u => u.Club)
            .WithMany(c => c.Members)
            .HasForeignKey(u => u.ClubId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}

public class ClubConfiguration : IEntityTypeConfiguration<Club>
{
    public void Configure(EntityTypeBuilder<Club> builder)
    {
        builder.HasQueryFilter(c => !c.IsDeleted);
        builder.Property(c => c.Name).HasMaxLength(150).IsRequired();
        builder.Property(c => c.Description).HasMaxLength(2000);
        builder.Property(c => c.Category).HasMaxLength(100);
        builder.Property(c => c.Status).HasConversion<string>().HasMaxLength(50);
        builder.HasIndex(c => c.Name).IsUnique();

        builder.HasOne(c => c.FacultyCoordinator)
            .WithMany()
            .HasForeignKey(c => c.FacultyCoordinatorId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(c => c.President)
            .WithMany()
            .HasForeignKey(c => c.PresidentId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}

public class EventConfiguration : IEntityTypeConfiguration<Event>
{
    public void Configure(EntityTypeBuilder<Event> builder)
    {
        builder.HasQueryFilter(e => !e.IsDeleted);
        builder.Property(e => e.Title).HasMaxLength(200).IsRequired();
        builder.Property(e => e.Description).HasMaxLength(4000);
        builder.Property(e => e.Category).HasMaxLength(100);
        builder.Property(e => e.Venue).HasMaxLength(200);
        builder.Property(e => e.Status).HasConversion<string>().HasMaxLength(50);
        builder.HasIndex(e => e.QrToken).IsUnique().HasFilter("\"QrToken\" IS NOT NULL");

        builder.HasOne(e => e.Club)
            .WithMany(c => c.Events)
            .HasForeignKey(e => e.ClubId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.CreatedBy)
            .WithMany()
            .HasForeignKey(e => e.CreatedById)
            .OnDelete(DeleteBehavior.NoAction);
    }
}

public class EventRegistrationConfiguration : IEntityTypeConfiguration<EventRegistration>
{
    public void Configure(EntityTypeBuilder<EventRegistration> builder)
    {
        builder.HasQueryFilter(r => !r.IsDeleted);
        builder.Property(r => r.Name).HasMaxLength(150).IsRequired();
        builder.Property(r => r.RollNumber).HasMaxLength(50).IsRequired();
        builder.Property(r => r.Branch).HasMaxLength(100);
        builder.Property(r => r.Email).HasMaxLength(256);
        builder.Property(r => r.Phone).HasMaxLength(20);

        // Prevent duplicate registration for the same event.
        builder.HasIndex(r => new { r.EventId, r.RollNumber }).IsUnique();

        builder.HasOne(r => r.Event)
            .WithMany(e => e.Registrations)
            .HasForeignKey(r => r.EventId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class RecruitmentApplicationConfiguration : IEntityTypeConfiguration<RecruitmentApplication>
{
    public void Configure(EntityTypeBuilder<RecruitmentApplication> builder)
    {
        builder.HasQueryFilter(a => !a.IsDeleted);
        builder.Property(a => a.Name).HasMaxLength(150).IsRequired();
        builder.Property(a => a.RollNumber).HasMaxLength(50).IsRequired();
        builder.Property(a => a.Branch).HasMaxLength(100);
        builder.Property(a => a.Email).HasMaxLength(256);
        builder.Property(a => a.Phone).HasMaxLength(20);
        builder.Property(a => a.InterestedDomain).HasMaxLength(150);
        builder.Property(a => a.WhyJoin).HasMaxLength(2000);
        builder.Property(a => a.Status).HasConversion<string>().HasMaxLength(50);

        builder.HasIndex(a => new { a.ClubId, a.RollNumber }).IsUnique();

        builder.HasOne(a => a.Club)
            .WithMany(c => c.Applications)
            .HasForeignKey(a => a.ClubId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(a => a.ReviewedBy)
            .WithMany()
            .HasForeignKey(a => a.ReviewedById)
            .OnDelete(DeleteBehavior.NoAction);
    }
}

public class AttendanceConfiguration : IEntityTypeConfiguration<Attendance>
{
    public void Configure(EntityTypeBuilder<Attendance> builder)
    {
        builder.HasQueryFilter(a => !a.IsDeleted);
        builder.HasIndex(a => a.EventRegistrationId).IsUnique();

        builder.HasOne(a => a.Event)
            .WithMany(e => e.Attendances)
            .HasForeignKey(a => a.EventId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(a => a.EventRegistration)
            .WithOne(r => r.Attendance)
            .HasForeignKey<Attendance>(a => a.EventRegistrationId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(a => a.MarkedBy)
            .WithMany()
            .HasForeignKey(a => a.MarkedById)
            .OnDelete(DeleteBehavior.NoAction);
    }
}

public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.HasQueryFilter(t => !t.IsDeleted);
        builder.Property(t => t.Token).HasMaxLength(200).IsRequired();
        builder.HasIndex(t => t.Token).IsUnique();
        builder.Ignore(t => t.IsActive);

        builder.HasOne(t => t.User)
            .WithMany(u => u.RefreshTokens)
            .HasForeignKey(t => t.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
