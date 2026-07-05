using ClubEase.Domain.Enums;

namespace ClubEase.Application.Features.Auth.Dtos;

public record LoginRequest(string Email, string Password);

public record RefreshTokenRequest(string RefreshToken);

public record AuthResponse(
    string AccessToken,
    string RefreshToken,
    DateTime ExpiresAt,
    UserDto User);

public record UserDto(
    Guid Id,
    string FullName,
    string Email,
    UserRole Role,
    Guid? ClubId,
    string? ClubName);
