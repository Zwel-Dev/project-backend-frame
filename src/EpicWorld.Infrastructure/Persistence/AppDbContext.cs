using Microsoft.EntityFrameworkCore;

namespace EpicWorld.Infrastructure.Persistence;

/// <summary>
/// Application database context (SQL Server). Starts empty — Epic World
/// entities (users, agents, bookings, …) and their <c>IEntityTypeConfiguration</c>
/// mappings are added in the feature phases, then migrated into a fresh
/// <c>epic_world</c> database via <c>dotnet ef</c>.
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        // Pick up any IEntityTypeConfiguration<T> defined in this assembly.
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
