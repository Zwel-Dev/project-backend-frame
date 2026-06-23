namespace EpicWorld.Application.Common.Interfaces;

/// <summary>
/// Reads the current user's identity from the incoming request context.
/// Every authenticated handler can inject this instead of reaching into
/// HttpContext or JWT claims directly.
/// </summary>
public interface ICurrentUserContext
{
    string? GetUserId();
    string? GetLicenseId();
    (string? UserId, string? LicenseId) GetUserAndLicense();
}
