using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace EpicWorld.Infrastructure.Persistence;

/// <summary>
/// Design-time factory for the EF CLI (`dotnet ef migrations add` / `database
/// update`). Lets the tooling build the context **without running the web
/// app** — so migrations can be generated before any database exists. Reads
/// the connection string from `ConnectionStrings__constring`, falling back to
/// a local SQL Server / LocalDB instance.
/// </summary>
public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var cs = Environment.GetEnvironmentVariable("ConnectionStrings__constring");
        if (string.IsNullOrWhiteSpace(cs) || cs.StartsWith("REPLACE"))
        {
            cs = "Server=(localdb)\\MSSQLLocalDB;Database=epic_world;Trusted_Connection=True;TrustServerCertificate=True;";
        }

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlServer(cs)
            .UseSnakeCaseNamingConvention()
            .Options;

        return new AppDbContext(options);
    }
}
