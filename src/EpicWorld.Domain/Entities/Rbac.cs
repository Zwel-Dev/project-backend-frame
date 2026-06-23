using EpicWorld.Domain.Enums;

namespace EpicWorld.Domain.Entities;

/// <summary>
/// A named permission set (`admin_roles`). `IsSystem` marks the 6 immutable
/// presets; custom roles are owner-authored at runtime.
/// </summary>
public class AdminRole : BaseEntity
{
    public string Code { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public bool IsSystem { get; set; }
    public long? CreatedById { get; set; }
    public User? CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }

    public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
    public ICollection<UserAdminRole> UserAdminRoles { get; set; } = new List<UserAdminRole>();
}

/// <summary>A capability in the catalogue (`permissions`), e.g. <c>bookings.refund</c>.</summary>
public class Permission : BaseEntity
{
    public string Code { get; set; } = null!;
    public string? Description { get; set; }

    public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
}

/// <summary>M:N role ↔ permission (`role_permissions`); composite key.</summary>
public class RolePermission
{
    public long AdminRoleId { get; set; }
    public AdminRole AdminRole { get; set; } = null!;
    public long PermissionId { get; set; }
    public Permission Permission { get; set; } = null!;
}

/// <summary>M:N admin user ↔ role (`user_admin_roles`); composite key.</summary>
public class UserAdminRole
{
    public long UserId { get; set; }
    public User User { get; set; } = null!;
    public long AdminRoleId { get; set; }
    public AdminRole AdminRole { get; set; } = null!;
    public DateTime AssignedAt { get; set; }
}

/// <summary>
/// Per-admin grant/deny on top of the role baseline (`admin_permission_overrides`).
/// Effective permissions = role permissions ∪ grants − denies.
/// </summary>
public class AdminPermissionOverride : BaseEntity
{
    public long UserId { get; set; }
    public User User { get; set; } = null!;
    public long PermissionId { get; set; }
    public Permission Permission { get; set; } = null!;
    public OverrideEffect Effect { get; set; }
    public long? GrantedById { get; set; }
    public User? GrantedBy { get; set; }
    public DateTime CreatedAt { get; set; }
}
