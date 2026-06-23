using EpicWorld.Domain.Enums;

namespace EpicWorld.Domain.Entities;

/// <summary>
/// Append-only audit trail (`audit_logs`) — every state-changing admin action
/// and money movement, with before/after snapshots (stored as JSON strings).
/// </summary>
public class AuditLog : BaseEntity
{
    public long? ActorUserId { get; set; }
    public User? ActorUser { get; set; }
    public string? ActorName { get; set; }
    public string Action { get; set; } = null!;
    public string EntityType { get; set; } = null!;
    public string EntityId { get; set; } = null!;
    public string? BeforeJson { get; set; }
    public string? AfterJson { get; set; }
    public string? IpAddress { get; set; }
    public DateTime CreatedAt { get; set; }
}

/// <summary>Key-value platform setting (`settings`) — pricing, flags, gateway, etc.</summary>
public class Setting : BaseEntity
{
    public string KeyName { get; set; } = null!;
    public string? Value { get; set; }
    public SettingGroup Group { get; set; } = SettingGroup.Platform;
    public string? Label { get; set; }
    public bool IsSecret { get; set; }
    public DateTime UpdatedAt { get; set; }
}
