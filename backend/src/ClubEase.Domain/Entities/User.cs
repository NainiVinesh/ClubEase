using ClubEase.Domain.Common;
using ClubEase.Domain.Enums;

namespace ClubEase.Domain.Entities;

/// <summary>
/// An authenticated platform user (Director, Faculty Coordinator, President or Member).
/// Students are guests and are never represented by this entity.
/// </summary>
public class User : BaseEntity
{
    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public UserRole Role { get; set; }

    public bool IsActive { get; set; } = true;

    /// <summary>Club this user belongs to (members) or is assigned to (president/faculty).</summary>
    public Guid? ClubId { get; set; }
    public Club? Club { get; set; }

    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
}
