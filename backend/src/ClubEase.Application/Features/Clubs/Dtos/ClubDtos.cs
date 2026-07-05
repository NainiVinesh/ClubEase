using ClubEase.Domain.Enums;

namespace ClubEase.Application.Features.Clubs.Dtos;

public record ClubDto(
    Guid Id,
    string Name,
    string Description,
    string Category,
    ClubStatus Status,
    string? RejectionReason,
    Guid? FacultyCoordinatorId,
    string? FacultyCoordinatorName,
    Guid? PresidentId,
    string? PresidentName,
    int MemberCount,
    int EventCount,
    DateTime CreatedAt);

public record CreateClubRequest(
    string Name,
    string Description,
    string Category,
    Guid? FacultyCoordinatorId,
    Guid? PresidentId);

public record UpdateClubRequest(
    string Name,
    string Description,
    string Category);

public record AssignFacultyRequest(Guid FacultyCoordinatorId);

public record AssignPresidentRequest(Guid PresidentId);

public record RejectClubRequest(string Reason);
