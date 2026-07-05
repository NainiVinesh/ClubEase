using ClubEase.Domain.Enums;

namespace ClubEase.Application.Features.Recruitment.Dtos;

public record RecruitmentApplicationDto(
    Guid Id,
    Guid ClubId,
    string ClubName,
    string Name,
    string RollNumber,
    string Branch,
    int Year,
    string Email,
    string Phone,
    string InterestedDomain,
    string WhyJoin,
    ApplicationStatus Status,
    DateTime CreatedAt);

/// <summary>Submitted by guest students; no authentication required.</summary>
public record CreateRecruitmentApplicationRequest(
    string Name,
    string RollNumber,
    string Branch,
    int Year,
    string Email,
    string Phone,
    string InterestedDomain,
    string WhyJoin);

public record UpdateApplicationStatusRequest(ApplicationStatus Status);
