using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using EpicWorld.Application.Common.Interfaces;
using EpicWorld.Application.Common.Interfaces.Identity;
using EpicWorld.Infrastructure.Identity;
using EpicWorld.Infrastructure.Persistence;
using EpicWorld.Infrastructure.Services;

namespace EpicWorld.Infrastructure;

/// <summary>
/// Infrastructure composition root. Lean skeleton after the EpicWorld cleanup:
/// the SQL Server DbContext plus the cross-cutting plumbing (current-user,
/// audit, error log). Feature services are registered here as they're built.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration,
        string? connectionString)
    {
        // The epic_world database is created later (EF migrations). Registering
        // the context does not open a connection at startup, so the app boots
        // even before the DB exists. Fall back to a LocalDB string if unset.
        var cs = string.IsNullOrWhiteSpace(connectionString) || connectionString.StartsWith("REPLACE")
            ? "Server=(localdb)\\MSSQLLocalDB;Database=epic_world;Trusted_Connection=True;TrustServerCertificate=True;"
            : connectionString;

        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(cs).UseSnakeCaseNamingConvention());
        // Expose the context through the Application seam.
        services.AddScoped<IAppDbContext>(sp => sp.GetRequiredService<AppDbContext>());

        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUserContext, CurrentUserContext>();
        services.AddScoped<IAuditLogger, AuditLogger>();
        services.AddSingleton<IAppErrorLogger, AppErrorLogger>();

        // Identity
        services.AddSingleton<IPasswordHasher, PasswordHasher>();
        services.AddSingleton<IJwtTokenService, JwtTokenService>();
        services.AddScoped<IPermissionResolver, PermissionResolver>();

        return services;
    }
}
