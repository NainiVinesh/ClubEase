using ClubEase.Domain.Common;
using ClubEase.Domain.Enums;

namespace ClubEase.Domain.Entities;

/// <summary>
/// A club event that flows through a multi-stage approval workflow before publication.
/// </summary>
public class Event : BaseEntity
{
    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string Category { get; set; } = string.Empty;

    public string Venue { get; set; } = string.Empty;

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public DateTime RegistrationDeadline { get; set; }

    public int MaxParticipants { get; set; }

    public string? PosterImageUrl { get; set; }

    public EventStatus Status { get; set; } = EventStatus.Draft;

    public string? RejectionReason { get; set; }

    /// <summary>Opaque token embedded in the event QR code, generated once the event is published.</summary>
    public Guid? QrToken { get; set; }

    public Guid ClubId { get; set; }
    public Club Club { get; set; } = null!;

    public Guid CreatedById { get; set; }
    public User CreatedBy { get; set; } = null!;

    public ICollection<EventRegistration> Registrations { get; set; } = new List<EventRegistration>();
    public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
}
