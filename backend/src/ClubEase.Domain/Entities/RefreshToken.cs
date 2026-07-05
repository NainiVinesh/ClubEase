using ClubEase.Domain.Common;

namespace ClubEase.Domain.Entities;

/// <summary>
/// A persisted refresh token used to obtain new access tokens without re-authenticating.
/// </summary>
public class RefreshToken : BaseEntity
{
    public string Token { get; set; } = string.Empty;

    public DateTime ExpiresAt { get; set; }

    public DateTime? RevokedAt { get; set; }

    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    public bool IsActive => RevokedAt is null && DateTime.UtcNow < ExpiresAt;
}
