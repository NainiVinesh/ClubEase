namespace ClubEase.API.Common;

/// <summary>Role name constants used in <c>[Authorize(Roles = ...)]</c> attributes.</summary>
public static class Roles
{
    public const string Director = "Director";
    public const string FacultyCoordinator = "FacultyCoordinator";
    public const string ClubPresident = "ClubPresident";
    public const string ClubMember = "ClubMember";

    public const string DirectorOrFaculty = Director + "," + FacultyCoordinator;
    public const string ClubStaff = Director + "," + FacultyCoordinator + "," + ClubPresident;
    public const string AnyAuthenticated = Director + "," + FacultyCoordinator + "," + ClubPresident + "," + ClubMember;
}
