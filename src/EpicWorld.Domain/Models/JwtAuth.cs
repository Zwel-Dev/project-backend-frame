namespace EpicWorld.Domain.Models;

/// <summary>Bound from the `JwtAuth` config section.</summary>
public class JwtAuth
{
    public string? Key { get; set; }
    public string? Issuer { get; set; }

    /// <summary>Access-token lifetime in minutes.</summary>
    public int TokenLifeTime { get; set; } = 60;

    /// <summary>Refresh-token lifetime in minutes.</summary>
    public int RefreshTokenExpiryMinutes { get; set; } = 480;

    /// <summary>Dev-only signing key used until a real secret is configured.</summary>
    public const string DevFallbackKey = "dev-only-insecure-signing-key-change-me-please-32+chars";

    /// <summary>
    /// The effective signing key — both the API's token *validation* (Program)
    /// and the *issuer* (JwtTokenService) call this so they always agree.
    /// </summary>
    public string ResolveKey() =>
        string.IsNullOrWhiteSpace(Key) || Key.StartsWith("REPLACE") ? DevFallbackKey : Key;
}
