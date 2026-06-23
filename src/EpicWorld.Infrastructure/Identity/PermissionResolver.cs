using EpicWorld.Application.Common.Interfaces;
using EpicWorld.Application.Common.Interfaces.Identity;
using EpicWorld.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace EpicWorld.Infrastructure.Identity;

/// <summary>
/// Effective-permission resolver (delegated admin). Reads the RBAC tables and
/// folds role permissions with the user's grant/deny overrides. Super Admin
/// returns the full catalogue and is never reducible.
/// </summary>
public class PermissionResolver : IPermissionResolver
{
    private const string SuperAdminCode = "SUPER_ADMIN";
    private readonly IAppDbContext _db;

    public PermissionResolver(IAppDbContext db) => _db = db;

    public async Task<IReadOnlySet<string>> GetEffectivePermissionsAsync(
        long userId,
        CancellationToken ct = default)
    {
        var roleIds = await _db.UserAdminRoles
            .Where(x => x.UserId == userId)
            .Select(x => x.AdminRoleId)
            .ToListAsync(ct);

        var roleCodes = await _db.AdminRoles
            .Where(r => roleIds.Contains(r.Id))
            .Select(r => r.Code)
            .ToListAsync(ct);

        // Super Admin ⇒ everything (overrides can't reduce it).
        if (roleCodes.Contains(SuperAdminCode))
        {
            var all = await _db.Permissions.Select(p => p.Code).ToListAsync(ct);
            return all.ToHashSet();
        }

        var effective = (await _db.RolePermissions
                .Where(rp => roleIds.Contains(rp.AdminRoleId))
                .Select(rp => rp.Permission.Code)
                .Distinct()
                .ToListAsync(ct))
            .ToHashSet();

        var overrides = await _db.AdminPermissionOverrides
            .Where(o => o.UserId == userId)
            .Select(o => new { Code = o.Permission.Code, o.Effect })
            .ToListAsync(ct);

        foreach (var o in overrides)
        {
            if (o.Effect == OverrideEffect.Grant)
            {
                effective.Add(o.Code);
            }
            else
            {
                effective.Remove(o.Code);
            }
        }

        return effective;
    }
}
