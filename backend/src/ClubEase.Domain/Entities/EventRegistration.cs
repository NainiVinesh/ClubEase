using ClubEase.Domain.Common;

namespace ClubEase.Domain.Entities;

/// <summary>
/// A guest student's registration for a published event. No authentication required.
/// A student may only register once per event (enforced by RollNumber + EventId).
/// </summary>
public class EventRegistration : BaseEntity
{
    public Guid EventId { get; set; }
    public Event Event { get; set; } = null!;

    public string Name { get; set; } = string.Empty;

    public string RollNumber { get; set; } = string.Empty;

    public string Branch { get; set; } = string.Empty;

    public int Year { get; set; }

    public string Email { get; set; } = string.Empty;

    public string Phone { get; set; } = string.Empty;

    public Attendance? Attendance { get; set; }
}
