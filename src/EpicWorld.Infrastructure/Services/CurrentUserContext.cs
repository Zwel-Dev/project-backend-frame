using Microsoft.AspNetCore.Http;
using EpicWorld.Application.Common.Interfaces;

namespace EpicWorld.Infrastructure.Services;

/// <summary>
/// Reads the current user's identity from JWT claims on the incoming request.
/// </summary>
public class CurrentUserContext : ICurrentUserContext
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserContext(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public string? GetUserId() =>
        _httpContextAccessor.HttpContext?.User?.FindFirst("userID")?.Value;

    public string? GetLicenseId() =>
        _httpContextAccessor.HttpContext?.User?.FindFirst("licenseID")?.Value;

    public (string? UserId, string? LicenseId) GetUserAndLicense() =>
        (GetUserId(), GetLicenseId());
}
