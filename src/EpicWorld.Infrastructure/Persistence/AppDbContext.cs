using EpicWorld.Application.Common.Interfaces;
using EpicWorld.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EpicWorld.Infrastructure.Persistence;

/// <summary>
/// Application database context (SQL Server, snake_case naming). Implements
/// <see cref="IAppDbContext"/> so Application handlers depend on the seam, not
/// the concrete context. Phase 5.1 maps the identity / RBAC / cross-cutting
/// tables; feature tables are added with their Phase 6 vertical slices.
/// </summary>
public class AppDbContext : DbContext, IAppDbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // Identity
    public DbSet<User> Users => Set<User>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    // RBAC
    public DbSet<AdminRole> AdminRoles => Set<AdminRole>();
    public DbSet<Permission> Permissions => Set<Permission>();
    public DbSet<RolePermission> RolePermissions => Set<RolePermission>();
    public DbSet<UserAdminRole> UserAdminRoles => Set<UserAdminRole>();
    public DbSet<AdminPermissionOverride> AdminPermissionOverrides => Set<AdminPermissionOverride>();

    // Cross-cutting
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<Setting> Settings => Set<Setting>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        // Pick up every IEntityTypeConfiguration<T> in this assembly.
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
