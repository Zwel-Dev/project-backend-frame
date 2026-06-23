using System.Security.Claims;
using System.Text.Json;
using EpicWorld.Application.Common.Interfaces;
using EpicWorld.Domain.Entities;
using Microsoft.AspNetCore.Http;

namespace EpicWorld.Infrastructure.Services;

/// <summary>
/// Persists an append-only <c>audit_logs</c> row for every state-changing
/// action (actor, action, entity, before/after snapshots, IP). When called
/// inside a unit-of-work transaction it commits atomically with the mutation.
/// </summary>
public class AuditLogger : IAuditLogger
{
    private readonly IAppDbContext _db;
    private readonly ICurrentUserContext _currentUser;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    public AuditLogger(
        IAppDbContext db,
        ICurrentUserContext currentUser,
        IHttpContextAccessor httpContextAccessor)
    {
        _db = db;
        _currentUser = currentUser;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task WriteAsync(
        string action,
        string entityType,
        string entityId,
        object? before,
        object? after,
        CancellationToken cancellationToken = default)
    {
        var user = _httpContextAccessor.HttpContext?.User;
        long? actorId = long.TryParse(_currentUser.GetUserId(), out var id) ? id : null;
        var actorName = user?.FindFirst(ClaimTypes.Email)?.Value ?? user?.FindFirst("email")?.Value;

        _db.AuditLogs.Add(new AuditLog
        {
            ActorUserId = actorId,
            ActorName = actorName,
            Action = action,
            EntityType = entityType,
            EntityId = entityId,
            BeforeJson = before is null ? null : JsonSerializer.Serialize(before, Json),
            AfterJson = after is null ? null : JsonSerializer.Serialize(after, Json),
            IpAddress = _httpContextAccessor.HttpContext?.Connection.RemoteIpAddress?.ToString(),
            CreatedAt = DateTime.UtcNow,
        });

        await _db.SaveChangesAsync(cancellationToken);
    }
}
