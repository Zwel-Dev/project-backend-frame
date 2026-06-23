using EpicWorld.Domain.Entities;
using EpicWorld.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EpicWorld.Infrastructure.Persistence.Configurations;

public class AdminRoleConfiguration : IEntityTypeConfiguration<AdminRole>
{
    public void Configure(EntityTypeBuilder<AdminRole> b)
    {
        b.HasKey(x => x.Id);
        b.Property(x => x.Code).HasMaxLength(40).IsRequired();
        b.HasIndex(x => x.Code).IsUnique();
        b.Property(x => x.Name).HasMaxLength(80).IsRequired();
        b.Property(x => x.Description).HasMaxLength(255);

        b.HasOne(x => x.CreatedBy)
            .WithMany()
            .HasForeignKey(x => x.CreatedById)
            .OnDelete(DeleteBehavior.NoAction);
    }
}

public class PermissionConfiguration : IEntityTypeConfiguration<Permission>
{
    public void Configure(EntityTypeBuilder<Permission> b)
    {
        b.HasKey(x => x.Id);
        b.Property(x => x.Code).HasMaxLength(60).IsRequired();
        b.HasIndex(x => x.Code).IsUnique();
        b.Property(x => x.Description).HasMaxLength(160);
    }
}

public class RolePermissionConfiguration : IEntityTypeConfiguration<RolePermission>
{
    public void Configure(EntityTypeBuilder<RolePermission> b)
    {
        b.HasKey(x => new { x.AdminRoleId, x.PermissionId });

        b.HasOne(x => x.AdminRole)
            .WithMany(r => r.RolePermissions)
            .HasForeignKey(x => x.AdminRoleId)
            .OnDelete(DeleteBehavior.Cascade);

        b.HasOne(x => x.Permission)
            .WithMany(p => p.RolePermissions)
            .HasForeignKey(x => x.PermissionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class UserAdminRoleConfiguration : IEntityTypeConfiguration<UserAdminRole>
{
    public void Configure(EntityTypeBuilder<UserAdminRole> b)
    {
        b.HasKey(x => new { x.UserId, x.AdminRoleId });

        b.HasOne(x => x.User)
            .WithMany(u => u.UserAdminRoles)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        b.HasOne(x => x.AdminRole)
            .WithMany(r => r.UserAdminRoles)
            .HasForeignKey(x => x.AdminRoleId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class AdminPermissionOverrideConfiguration : IEntityTypeConfiguration<AdminPermissionOverride>
{
    public void Configure(EntityTypeBuilder<AdminPermissionOverride> b)
    {
        b.HasKey(x => x.Id);
        b.Property(x => x.Effect).HasConversion(EnumConverters.Lower<OverrideEffect>()).HasMaxLength(10).IsRequired();

        // One decision per (admin, permission).
        b.HasIndex(x => new { x.UserId, x.PermissionId }).IsUnique();

        b.HasOne(x => x.User)
            .WithMany(u => u.PermissionOverrides)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        b.HasOne(x => x.Permission)
            .WithMany()
            .HasForeignKey(x => x.PermissionId)
            .OnDelete(DeleteBehavior.Cascade);

        b.HasOne(x => x.GrantedBy)
            .WithMany()
            .HasForeignKey(x => x.GrantedById)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
