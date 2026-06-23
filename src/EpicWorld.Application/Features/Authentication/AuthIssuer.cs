using EpicWorld.Application.Common.Interfaces;
using EpicWorld.Application.Common.Interfaces.Identity;
using EpicWorld.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EpicWorld.Application.Features.Authentication;

/// <summary>
/// Shared token-issuing logic for login + refresh: mints an access token,
/// persists a hashed refresh token, stamps last-login, and shapes the result.
/// </summary>
internal static class AuthIssuer
{
    public static async Task<AuthResultDto> IssueAsync(
        IAppDbContext db,
        IJwtTokenService jwt,
        User user,
        CancellationToken ct)
    {
        var roleCodes = await db.UserAdminRoles
            .Where(x => x.UserId == user.Id)
            .Select(x => x.AdminRole.Code)
            .ToListAsync(ct);

        var access = jwt.CreateAccessToken(user, roleCodes);
        var refreshRaw = jwt.CreateRefreshToken();

        db.RefreshTokens.Add(new RefreshToken
        {
            UserId = user.Id,
            TokenHash = jwt.HashToken(refreshRaw),
            ExpiresAt = jwt.GetRefreshTokenExpiry(),
            CreatedAt = DateTime.UtcNow,
        });
        user.LastLoginAt = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);

        return new AuthResultDto
        {
            AccessToken = access.Token,
            RefreshToken = refreshRaw,
            ExpiresIn = access.ExpiresInSeconds,
            User = AuthUserDto.From(user, roleCodes),
        };
    }
}
