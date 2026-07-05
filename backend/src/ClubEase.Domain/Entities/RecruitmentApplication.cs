using ClubEase.Domain.Common;
using ClubEase.Domain.Enums;

namespace ClubEase.Domain.Entities;

/// <summary>
/// A guest student's application to join a club's recruitment drive. Reviewed by the President.
/// </summary>
public class RecruitmentApplication : BaseEntity
{
    public Guid ClubId { get; set; }
    public Club Club { get; set; } = null!;

    public string Name { get; set; } = string.Empty;

    public string RollNumber { get; set; } = string.Empty;

    public string Branch { get; set; } = string.Empty;

    public int Year { get; set; }

    public string Email { get; set; } = string.Empty;

    public string Phone { get; set; } = string.Empty;

    public string InterestedDomain { get; set; } = string.Empty;

    public string WhyJoin { get; set; } = string.Empty;

    public ApplicationStatus Status { get; set; } = ApplicationStatus.Pending;

    public Guid? ReviewedById { get; set; }
    public User? ReviewedBy { get; set; }
}
