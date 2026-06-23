using EpicWorld.Domain.Entities;

namespace EpicWorld.Application.Common.Interfaces.Identity;

/// <summary>A freshly-minted access token.</summary>
public record AccessToken(string Token, DateTime ExpiresAtUtc, int ExpiresInSeconds);

/// <summary>Issues access tokens and opaque refresh tokens (Infrastructure).</summary>
public interface IJwtTokenService
{
    /// <summary>Signed JWT carrying the user's id, email and admin role codes.</summary>
    AccessToken CreateAccessToken(User user, IEnumerable<string> roleCodes);

    /// <summary>A high-entropy opaque refresh token (the raw value, shown once).</summary>
    string CreateRefreshToken();

    /// <summary>SHA-256 hash stored at rest (raw refresh tokens are never persisted).</summary>
    string HashToken(string rawToken);

    /// <summary>Absolute expiry for a newly-issued refresh token.</summary>
    DateTime GetRefreshTokenExpiry();
}
