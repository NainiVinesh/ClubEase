using ClubEase.Domain.Common;
using ClubEase.Domain.Enums;

namespace ClubEase.Domain.Entities;

/// <summary>
/// A college club. Requires Director approval before it becomes active.
/// </summary>
public class Club : BaseEntity
{
    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string Category { get; set; } = string.Empty;

    public ClubStatus Status { get; set; } = ClubStatus.PendingApproval;

    /// <summary>Reason captured when the Director rejects the club request.</summary>
    public string? RejectionReason { get; set; }

    public Guid? FacultyCoordinatorId { get; set; }
    public User? FacultyCoordinator { get; set; }

    public Guid? PresidentId { get; set; }
    public User? President { get; set; }

    public ICollection<User> Members { get; set; } = new List<User>();
    public ICollection<Event> Events { get; set; } = new List<Event>();
    public ICollection<RecruitmentApplication> Applications { get; set; } = new List<RecruitmentApplication>();
}
