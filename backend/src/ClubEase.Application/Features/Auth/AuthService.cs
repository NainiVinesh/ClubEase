using AutoMapper;
using ClubEase.Application.Common.Exceptions;
using ClubEase.Application.Common.Interfaces;
using ClubEase.Application.Common.Settings;
using ClubEase.Application.Features.Auth.Dtos;
using ClubEase.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace ClubEase.Application.Features.Auth;

public class AuthService : IAuthService
{
    private readonly IUnitOfWork _uow;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenService _jwt;
    private readonly IMapper _mapper;
    private readonly JwtSettings _jwtSettings;

    public AuthService(
        IUnitOfWork uow,
        IPasswordHasher passwordHasher,
        IJwtTokenService jwt,
        IMapper mapper,
        IOptions<JwtSettings> jwtSettings)
    {
        _uow = uow;
        _passwordHasher = passwordHasher;
        _jwt = jwt;
        _mapper = mapper;
        _jwtSettings = jwtSettings.Value;
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        var user = await _uow.Users.Query()
            .Include(u => u.Club)
            .FirstOrDefaultAsync(u => u.Email == request.Email.ToLower(), ct);

        if (user is null || !user.IsActive || !_passwordHasher.Verify(request.Password, user.PasswordHash))
            throw new UnauthorizedException("Invalid email or password.");

        return await IssueTokensAsync(user, ct);
    }

    public async Task<AuthResponse> RefreshAsync(RefreshTokenRequest request, CancellationToken ct = default)
    {
        var token = await _uow.RefreshTokens.Query()
            .Include(t => t.User).ThenInclude(u => u.Club)
            .FirstOrDefaultAsync(t => t.Token == request.RefreshToken, ct);

        if (token is null || !token.IsActive)
            throw new UnauthorizedException("Invalid or expired refresh token.");

        // Rotate: revoke the presented token before issuing a new pair.
        token.RevokedAt = DateTime.UtcNow;
        _uow.RefreshTokens.Update(token);

        return await IssueTokensAsync(token.User, ct);
    }

    public async Task LogoutAsync(RefreshTokenRequest request, CancellationToken ct = default)
    {
        var token = await _uow.RefreshTokens.Query(asNoTracking: false)
            .FirstOrDefaultAsync(t => t.Token == request.RefreshToken, ct);

        if (token is not null && token.IsActive)
        {
            token.RevokedAt = DateTime.UtcNow;
            _uow.RefreshTokens.Update(token);
            await _uow.SaveChangesAsync(ct);
        }
    }

    private async Task<AuthResponse> IssueTokensAsync(User user, CancellationToken ct)
    {
        var access = _jwt.GenerateAccessToken(user);
        var refresh = new RefreshToken
        {
            Token = _jwt.GenerateRefreshToken(),
            ExpiresAt = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenDays),
            UserId = user.Id
        };

        await _uow.RefreshTokens.AddAsync(refresh, ct);
        await _uow.SaveChangesAsync(ct);

        return new AuthResponse(access.AccessToken, refresh.Token, access.AccessTokenExpiresAt, _mapper.Map<UserDto>(user));
    }
}
