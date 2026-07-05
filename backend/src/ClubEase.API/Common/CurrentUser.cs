using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using ClubEase.Application.Common.Interfaces;
using ClubEase.Domain.Enums;
using ClubEase.Infrastructure.Security;

namespace ClubEase.API.Common;

/// <summary>Resolves the authenticated user from the current HTTP request's claims.</summary>
public class CurrentUser : ICurrentUser
{
    private readonly IHttpContextAccessor _accessor;

    public CurrentUser(IHttpContextAccessor accessor) => _accessor = accessor;

    private ClaimsPrincipal? Principal => _accessor.HttpContext?.User;

    public bool IsAuthenticated => Principal?.Identity?.IsAuthenticated ?? false;

    public Guid? UserId =>
        TryParseGuid(Principal?.FindFirstValue(JwtRegisteredClaimNames.Sub)
                     ?? Principal?.FindFirstValue(ClaimTypes.NameIdentifier));

    public UserRole? Role =>
        Enum.TryParse<UserRole>(Principal?.FindFirstValue(ClaimTypes.Role), out var role) ? role : null;

    public Guid? ClubId => TryParseGuid(Principal?.FindFirstValue(ClubEaseClaims.ClubId));

    private static Guid? TryParseGuid(string? value) =>
        Guid.TryParse(value, out var guid) ? guid : null;
}
