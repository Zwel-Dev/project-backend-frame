using EpicWorld.Domain.Entities;
using EpicWorld.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EpicWorld.Infrastructure.Persistence.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> b)
    {
        b.HasKey(x => x.Id);

        b.Property(x => x.PublicId).IsRequired();
        b.HasIndex(x => x.PublicId).IsUnique();

        b.Property(x => x.Name).HasMaxLength(120).IsRequired();
        b.Property(x => x.Email).HasMaxLength(190).IsRequired();
        b.HasIndex(x => x.Email).IsUnique();
        b.Property(x => x.PasswordHash).HasMaxLength(255).IsRequired();
        b.Property(x => x.AvatarUrl).HasMaxLength(500);

        b.Property(x => x.Role).HasConversion(EnumConverters.Lower<AccountRole>()).HasMaxLength(20).IsRequired();
        b.Property(x => x.Tier).HasConversion<string>().HasMaxLength(20).IsRequired();
        b.Property(x => x.Status).HasConversion(EnumConverters.Lower<AccountStatus>()).HasMaxLength(20).IsRequired();
        b.Property(x => x.DecisionReason).HasMaxLength(255);
        b.HasIndex(x => x.Role);

        // Self-reference (who decided the access request). NoAction avoids a
        // self-cascade cycle; users are soft-deleted anyway.
        b.HasOne(x => x.DecidedBy)
            .WithMany()
            .HasForeignKey(x => x.DecidedById)
            .OnDelete(DeleteBehavior.NoAction);

        // Soft delete: hide deleted rows by default.
        b.HasQueryFilter(x => x.DeletedAt == null);
    }
}

public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> b)
    {
        b.HasKey(x => x.Id);
        b.Property(x => x.TokenHash).HasMaxLength(255).IsRequired();
        b.HasIndex(x => x.TokenHash).IsUnique();
        b.HasIndex(x => x.UserId);

        b.HasOne(x => x.User)
            .WithMany(u => u.RefreshTokens)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
