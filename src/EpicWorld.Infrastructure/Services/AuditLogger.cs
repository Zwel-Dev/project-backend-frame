using Microsoft.Extensions.Logging;
using EpicWorld.Application.Common.Interfaces;

namespace EpicWorld.Infrastructure.Services;

/// <summary>
/// Skeleton audit logger — writes to the app log for now. Phase 6 swaps the
/// body to persist an <c>audit_logs</c> row (actor/action/entity/before/after)
/// inside the same transaction as the mutation.
/// </summary>
public class AuditLogger : IAuditLogger
{
    private readonly ILogger<AuditLogger> _logger;
    private readonly ICurrentUserContext _currentUser;

    public AuditLogger(ILogger<AuditLogger> logger, ICurrentUserContext currentUser)
    {
        _logger = logger;
        _currentUser = currentUser;
    }

    public Task WriteAsync(
        string action,
        string entityType,
        string entityId,
        object? before,
        object? after,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "AUDIT actor={Actor} action={Action} entity={EntityType}:{EntityId}",
            _currentUser.GetUserId() ?? "system", action, entityType, entityId);
        return Task.CompletedTask;
    }
}
