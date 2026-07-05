using ClubEase.Domain.Entities;

namespace ClubEase.Application.Common.Interfaces;

public record TokenResult(string AccessToken, DateTime AccessTokenExpiresAt);

/// <summary>Generates signed JWT access tokens and opaque refresh tokens.</summary>
public interface IJwtTokenService
{
    TokenResult GenerateAccessToken(User user);
    string GenerateRefreshToken();
}
