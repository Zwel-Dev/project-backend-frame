namespace EpicWorld.Application.Common.Interfaces.Identity;

/// <summary>
/// Resolves an admin's effective permission set — the server-side authority
/// that mirrors the Angular <c>effectivePermissions</c>: role permissions
/// ∪ explicit grants − explicit denies, with Super Admin short-circuiting to
/// the full catalogue.
/// </summary>
public interface IPermissionResolver
{
    Task<IReadOnlySet<string>> GetEffectivePermissionsAsync(long userId, CancellationToken ct = default);
}
