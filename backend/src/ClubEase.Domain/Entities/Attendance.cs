using ClubEase.Domain.Common;

namespace ClubEase.Domain.Entities;

/// <summary>
/// Records that a registered student was checked in for an event via QR scan.
/// One record per registration (enforced by a unique index).
/// </summary>
public class Attendance : BaseEntity
{
    public Guid EventId { get; set; }
    public Event Event { get; set; } = null!;

    public Guid EventRegistrationId { get; set; }
    public EventRegistration EventRegistration { get; set; } = null!;

    public DateTime ScannedAt { get; set; } = DateTime.UtcNow;

    /// <summary>Club member who performed the QR scan.</summary>
    public Guid MarkedById { get; set; }
    public User MarkedBy { get; set; } = null!;
}
