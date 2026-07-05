using ClubEase.Application.Common.Interfaces;

namespace ClubEase.Infrastructure.Security;

/// <summary>BCrypt-based password hasher.</summary>
public class PasswordHasher : IPasswordHasher
{
    public string Hash(string password) => BCrypt.Net.BCrypt.HashPassword(password);

    public bool Verify(string password, string hash) => BCrypt.Net.BCrypt.Verify(password, hash);
}
