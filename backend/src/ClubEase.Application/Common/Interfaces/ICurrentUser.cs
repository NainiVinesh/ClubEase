using ClubEase.Domain.Enums;

namespace ClubEase.Application.Common.Interfaces;

/// <summary>
/// Provides access to the currently authenticated user resolved from the request.
/// </summary>
public interface ICurrentUser
{
    Guid? UserId { get; }
    UserRole? Role { get; }
    Guid? ClubId { get; }
    bool IsAuthenticated { get; }
}
