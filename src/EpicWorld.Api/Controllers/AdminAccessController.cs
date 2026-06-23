using Asp.Versioning;
using EpicWorld.Api.Authorization;
using EpicWorld.Application.Common.Interfaces;
using EpicWorld.Application.Common.Interfaces.Identity;
using EpicWorld.Application.Common.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EpicWorld.Api.Controllers;

/// <summary>
/// Demonstrates RBAC end-to-end (Phase 5.5): the caller's resolved permission
/// set, and a permission-gated endpoint. Real admin/role management endpoints
/// build on this in Phase 6.
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/admin")]
[ApiExplorerSettings(GroupName = "Admin-API")]
public class AdminAccessController : ControllerBase
{
    private readonly IAppDbContext _db;
    private readonly IPermissionResolver _resolver;
    private readonly ICurrentUserContext _currentUser;

    public AdminAccessController(
        IAppDbContext db,
        IPermissionResolver resolver,
        ICurrentUserContext currentUser)
    {
        _db = db;
        _resolver = resolver;
        _currentUser = currentUser;
    }

    /// <summary>The caller's effective permissions (any authenticated admin).</summary>
    [Authorize]
    [HttpGet("me/permissions")]
    public async Task<IActionResult> MyPermissions(CancellationToken ct)
    {
        if (!long.TryParse(_currentUser.GetUserId(), out var userId))
        {
            return Unauthorized();
        }
        var permissions = await _resolver.GetEffectivePermissionsAsync(userId, ct);
        return Ok(ApiResponse.Ok(permissions.OrderBy(p => p).ToArray()));
    }

    /// <summary>List roles — gated on `admins.manage` (returns 403 without it).</summary>
    [HasPermission("admins.manage")]
    [HttpGet("roles")]
    public async Task<IActionResult> Roles(CancellationToken ct)
    {
        var roles = await _db.AdminRoles
            .OrderBy(r => r.Code)
            .Select(r => new { r.Code, r.Name, r.Description, r.IsSystem })
            .ToListAsync(ct);
        return Ok(ApiResponse.Ok(roles));
    }
}
