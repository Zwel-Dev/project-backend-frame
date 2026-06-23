using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using EpicWorld.Application.Common.Interfaces.Identity;
using EpicWorld.Domain.Entities;
using EpicWorld.Domain.Models;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace EpicWorld.Infrastructure.Identity;

/// <summary>
/// Issues signed access tokens (HMAC-SHA256) and opaque refresh tokens. Signs
/// with the same key the API validates with (<see cref="JwtAuth.ResolveKey"/>),
/// so issue and validate always agree.
/// </summary>
public class JwtTokenService : IJwtTokenService
{
    private readonly JwtAuth _options;

    public JwtTokenService(IOptions<JwtAuth> options)
    {
        _options = options.Value;
    }

    public AccessToken CreateAccessToken(User user, IEnumerable<string> roleCodes)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.ResolveKey()));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var now = DateTime.UtcNow;
        var lifetime = _options.TokenLifeTime <= 0 ? 60 : _options.TokenLifeTime;
        var expires = now.AddMinutes(lifetime);

        var claims = new List<Claim>
        {
            new("userID", user.Id.ToString()),
            new(JwtRegisteredClaimNames.Sub, user.PublicId.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email),
            new("accountRole", user.Role.ToString().ToLowerInvariant()),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
        };
        claims.AddRange(roleCodes.Select(code => new Claim(ClaimTypes.Role, code)));

        var token = new JwtSecurityToken(
            issuer: _options.Issuer,
            audience: _options.Issuer,
            claims: claims,
            notBefore: now,
            expires: expires,
            signingCredentials: creds);

        var jwt = new JwtSecurityTokenHandler().WriteToken(token);
        return new AccessToken(jwt, expires, (int)(expires - now).TotalSeconds);
    }

    public string CreateRefreshToken() => Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));

    public string HashToken(string rawToken) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(rawToken)));

    public DateTime GetRefreshTokenExpiry()
    {
        var minutes = _options.RefreshTokenExpiryMinutes <= 0 ? 480 : _options.RefreshTokenExpiryMinutes;
        return DateTime.UtcNow.AddMinutes(minutes);
    }
}
