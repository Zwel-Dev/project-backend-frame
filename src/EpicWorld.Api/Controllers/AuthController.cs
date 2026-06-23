using Asp.Versioning;
using EpicWorld.Application.Common.Exceptions;
using EpicWorld.Application.Common.Interfaces;
using EpicWorld.Application.Common.Models;
using EpicWorld.Application.Features.Authentication;
using EpicWorld.Application.Features.Authentication.Commands;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EpicWorld.Api.Controllers;

/// <summary>
/// Admin authentication: login, refresh-token rotation, logout, and the
/// current-user probe. All responses use the standard <see cref="ApiResponse{T}"/>.
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/auth")]
[ApiExplorerSettings(GroupName = "Admin-API")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ICurrentUserContext _currentUser;
    private readonly IAppDbContext _db;

    public AuthController(IMediator mediator, ICurrentUserContext currentUser, IAppDbContext db)
    {
        _mediator = mediator;
        _currentUser = currentUser;
        _db = db;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginCommand command, CancellationToken ct) =>
        Ok(ApiResponse.Ok(await _mediator.Send(command, ct)));

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh(RefreshTokenCommand command, CancellationToken ct) =>
        Ok(ApiResponse.Ok(await _mediator.Send(command, ct)));

    [HttpPost("logout")]
    public async Task<IActionResult> Logout(LogoutCommand command, CancellationToken ct)
    {
        await _mediator.Send(command, ct);
        return Ok(ApiResponse.Ok<object?>(null, "Signed out."));
    }

    /// <summary>The signed-in admin (proves auth + current-user resolution).</summary>
    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> Me(CancellationToken ct)
    {
        if (!long.TryParse(_currentUser.GetUserId(), out var userId))
        {
            throw new UnauthorizedAccessException("Not authenticated.");
        }

        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId, ct)
                   ?? throw new NotFoundException("User", userId);

        var roleCodes = await _db.UserAdminRoles
            .Where(x => x.UserId == userId)
            .Select(x => x.AdminRole.Code)
            .ToListAsync(ct);

        return Ok(ApiResponse.Ok(AuthUserDto.From(user, roleCodes)));
    }
}
