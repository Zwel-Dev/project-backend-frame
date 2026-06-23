using EpicWorld.Domain.Entities;
using EpicWorld.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EpicWorld.Infrastructure.Persistence.Configurations;

public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> b)
    {
        b.HasKey(x => x.Id);
        b.Property(x => x.ActorName).HasMaxLength(160);
        b.Property(x => x.Action).HasMaxLength(80).IsRequired();
        b.Property(x => x.EntityType).HasMaxLength(60).IsRequired();
        b.Property(x => x.EntityId).HasMaxLength(60).IsRequired();
        b.Property(x => x.IpAddress).HasMaxLength(45);
        // BeforeJson / AfterJson stay nvarchar(max) by default.

        b.HasIndex(x => new { x.EntityType, x.EntityId });
        b.HasIndex(x => new { x.ActorUserId, x.CreatedAt });

        b.HasOne(x => x.ActorUser)
            .WithMany()
            .HasForeignKey(x => x.ActorUserId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}

public class SettingConfiguration : IEntityTypeConfiguration<Setting>
{
    public void Configure(EntityTypeBuilder<Setting> b)
    {
        b.HasKey(x => x.Id);
        b.Property(x => x.KeyName).HasMaxLength(120).IsRequired();
        b.HasIndex(x => x.KeyName).IsUnique();
        b.Property(x => x.Label).HasMaxLength(160);
        b.Property(x => x.Group).HasConversion(EnumConverters.Lower<SettingGroup>()).HasMaxLength(20).IsRequired();
        // Value stays nvarchar(max) by default.
    }
}
