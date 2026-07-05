namespace ClubEase.Domain.Enums;

/// <summary>
/// Authenticated user roles. Students are guests and never have a role.
/// </summary>
public enum UserRole
{
    Director = 1,
    FacultyCoordinator = 2,
    ClubPresident = 3,
    ClubMember = 4
}
