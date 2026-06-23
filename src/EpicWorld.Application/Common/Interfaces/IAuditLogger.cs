namespace EpicWorld.Application.Common.Interfaces;

/// <summary>
/// Append-only audit trail for every state-changing admin action and money
/// movement (before/after snapshots). The infrastructure impl persists to the
/// <c>audit_logs</c> table once that entity lands; until then it logs.
/// </summary>
public interface IAuditLogger
{
    Task WriteAsync(
        string action,
        string entityType,
        string entityId,
        object? before,
        object? after,
        CancellationToken cancellationToken = default);
}
