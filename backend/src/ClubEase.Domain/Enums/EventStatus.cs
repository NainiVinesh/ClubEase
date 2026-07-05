namespace ClubEase.Domain.Enums;

/// <summary>
/// Lifecycle of an event. Only <see cref="Published"/> events are visible to students.
/// Draft -> PendingFacultyApproval -> PendingDirectorApproval -> Published -> Completed.
/// </summary>
public enum EventStatus
{
    Draft = 1,
    PendingFacultyApproval = 2,
    PendingDirectorApproval = 3,
    Published = 4,
    Completed = 5,
    Rejected = 6
}
