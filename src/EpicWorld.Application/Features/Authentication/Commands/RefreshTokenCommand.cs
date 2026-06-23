using EpicWorld.Application.Common.Interfaces;
using EpicWorld.Application.Common.Interfaces.Identity;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EpicWorld.Application.Features.Authentication.Commands;

/// <summary>Exchange a valid refresh token for a new pair (rotates the old one).</summary>
public record RefreshTokenCommand(string RefreshToken) : IRequest<AuthResultDto>;

public class RefreshTokenCommandValidator : AbstractValidator<RefreshTokenCommand>
{
    public RefreshTokenCommandValidator() => RuleFor(x => x.RefreshToken).NotEmpty();
}

public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, AuthResultDto>
{
    private readonly IAppDbContext _db;
    private readonly IJwtTokenService _jwt;

    public RefreshTokenCommandHandler(IAppDbContext db, IJwtTokenService jwt)
    {
        _db = db;
        _jwt = jwt;
    }

    public async Task<AuthResultDto> Handle(RefreshTokenCommand request, CancellationToken ct)
    {
        var hash = _jwt.HashToken(request.RefreshToken);
        var now = DateTime.UtcNow;

        var token = await _db.RefreshTokens
            .Include(t => t.User)
            .FirstOrDefaultAsync(t => t.TokenHash == hash && t.RevokedAt == null && t.ExpiresAt > now, ct);

        if (token is null || token.User is null)
        {
            throw new UnauthorizedAccessException("Invalid or expired refresh token.");
        }

        // Single-use: rotate — revoke the presented token, issue a fresh pair.
        token.RevokedAt = now;
        return await AuthIssuer.IssueAsync(_db, _jwt, token.User, ct);
    }
}
