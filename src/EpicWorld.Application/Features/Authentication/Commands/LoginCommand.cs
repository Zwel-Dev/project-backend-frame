using EpicWorld.Application.Common.Exceptions;
using EpicWorld.Application.Common.Interfaces;
using EpicWorld.Application.Common.Interfaces.Identity;
using EpicWorld.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EpicWorld.Application.Features.Authentication.Commands;

/// <summary>Authenticate with email + password; issues an access + refresh token.</summary>
public record LoginCommand(string Email, string Password) : IRequest<AuthResultDto>;

public class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty();
    }
}

public class LoginCommandHandler : IRequestHandler<LoginCommand, AuthResultDto>
{
    private readonly IAppDbContext _db;
    private readonly IPasswordHasher _hasher;
    private readonly IJwtTokenService _jwt;

    public LoginCommandHandler(IAppDbContext db, IPasswordHasher hasher, IJwtTokenService jwt)
    {
        _db = db;
        _hasher = hasher;
        _jwt = jwt;
    }

    public async Task<AuthResultDto> Handle(LoginCommand request, CancellationToken ct)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == email, ct);

        // Same message whether the user is missing or the password is wrong (no enumeration).
        if (user is null || !_hasher.Verify(request.Password, user.PasswordHash))
        {
            throw new UnauthorizedAccessException("Invalid email or password.");
        }

        var blocked = user.Status switch
        {
            AccountStatus.Pending => "Your admin access request is awaiting approval.",
            AccountStatus.Rejected => "Your admin access request was declined.",
            AccountStatus.Inactive => "This account has been deactivated.",
            AccountStatus.Suspended => "This account is suspended.",
            AccountStatus.Banned => "This account is banned.",
            _ => null,
        };
        if (blocked is not null)
        {
            throw new ForbiddenAccessException(blocked);
        }

        return await AuthIssuer.IssueAsync(_db, _jwt, user, ct);
    }
}
