using EpicWorld.Application.Common.Interfaces;
using EpicWorld.Application.Common.Interfaces.Identity;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EpicWorld.Application.Features.Authentication.Commands;

/// <summary>Revoke the presented refresh token (idempotent).</summary>
public record LogoutCommand(string? RefreshToken) : IRequest<Unit>;

public class LogoutCommandHandler : IRequestHandler<LogoutCommand, Unit>
{
    private readonly IAppDbContext _db;
    private readonly IJwtTokenService _jwt;

    public LogoutCommandHandler(IAppDbContext db, IJwtTokenService jwt)
    {
        _db = db;
        _jwt = jwt;
    }

    public async Task<Unit> Handle(LogoutCommand request, CancellationToken ct)
    {
        if (!string.IsNullOrWhiteSpace(request.RefreshToken))
        {
            var hash = _jwt.HashToken(request.RefreshToken);
            var token = await _db.RefreshTokens
                .FirstOrDefaultAsync(t => t.TokenHash == hash && t.RevokedAt == null, ct);
            if (token is not null)
            {
                token.RevokedAt = DateTime.UtcNow;
                await _db.SaveChangesAsync(ct);
            }
        }
        return Unit.Value;
    }
}
