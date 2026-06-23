using EpicWorld.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace EpicWorld.Application.Common.Interfaces;

/// <summary>
/// The data seam for Application handlers — exposes the entity sets without
/// binding handlers to the concrete <c>AppDbContext</c> (Infrastructure).
/// Keeps CQRS handlers persistence-agnostic and unit-testable.
/// </summary>
public interface IAppDbContext
{
    DbSet<User> Users { get; }
    DbSet<RefreshToken> RefreshTokens { get; }
    DbSet<AdminRole> AdminRoles { get; }
    DbSet<Permission> Permissions { get; }
    DbSet<RolePermission> RolePermissions { get; }
    DbSet<UserAdminRole> UserAdminRoles { get; }
    DbSet<AdminPermissionOverride> AdminPermissionOverrides { get; }
    DbSet<AuditLog> AuditLogs { get; }
    DbSet<Setting> Settings { get; }

    /// <summary>Transaction/connection facade — used by the unit-of-work behaviour.</summary>
    DatabaseFacade Database { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
