using EpicWorld.Domain.Enums;

namespace EpicWorld.Domain.Entities;

/// <summary>Common surrogate key for all entities (snake_case `id` in SQL).</summary>
public abstract class BaseEntity
{
    public long Id { get; set; }
}

/// <summary>
/// A platform account — customer, agent or admin (maps to `users`). Carries the
/// delegated-admin pieces: roles + per-admin permission overrides and the self
/// sign-up → approval workflow fields.
/// </summary>
public class User : BaseEntity
{
    public Guid PublicId { get; set; }
    public string Name { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;
    public string? AvatarUrl { get; set; }

    public AccountRole Role { get; set; } = AccountRole.Customer;
    public LoyaltyTier Tier { get; set; } = LoyaltyTier.Explorer;
    public int Points { get; set; }
    public AccountStatus Status { get; set; } = AccountStatus.Active;
    public bool TwoFactorEnabled { get; set; }
    public DateTime? EmailVerifiedAt { get; set; }
    public DateTime? LastLoginAt { get; set; }

    // Admin access-request workflow (delegated admin).
    public DateTime? RequestedAt { get; set; }
    public long? DecidedById { get; set; }
    public User? DecidedBy { get; set; }
    public DateTime? DecidedAt { get; set; }
    public string? DecisionReason { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }

    // Navigations
    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
    public ICollection<UserAdminRole> UserAdminRoles { get; set; } = new List<UserAdminRole>();
    public ICollection<AdminPermissionOverride> PermissionOverrides { get; set; } = new List<AdminPermissionOverride>();
}

/// <summary>Hashed, single-use refresh token for JWT rotation (`refresh_tokens`).</summary>
public class RefreshToken : BaseEntity
{
    public long UserId { get; set; }
    public User User { get; set; } = null!;
    public string TokenHash { get; set; } = null!;
    public DateTime ExpiresAt { get; set; }
    public DateTime? RevokedAt { get; set; }
    public DateTime CreatedAt { get; set; }
}
