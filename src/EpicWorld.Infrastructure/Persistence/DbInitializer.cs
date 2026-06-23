using EpicWorld.Domain.Entities;
using EpicWorld.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace EpicWorld.Infrastructure.Persistence;

/// <summary>
/// Applies pending migrations and seeds reference data idempotently: the
/// permission catalogue, the 6 system roles + their permission map, platform
/// settings, and a bootstrap Super Admin. Safe to run on every startup.
/// </summary>
public static class DbInitializer
{
    public static async Task MigrateAndSeedAsync(
        AppDbContext db,
        string? bootstrapAdminPassword,
        CancellationToken ct = default)
    {
        await db.Database.MigrateAsync(ct);
        await SeedAsync(db, bootstrapAdminPassword, ct);
    }

    public static async Task SeedAsync(
        AppDbContext db,
        string? bootstrapAdminPassword,
        CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;

        // 1. Permissions ------------------------------------------------------
        var existingPerms = await db.Permissions.ToDictionaryAsync(p => p.Code, ct);
        foreach (var (code, desc) in Permissions)
        {
            if (!existingPerms.ContainsKey(code))
            {
                var p = new Permission { Code = code, Description = desc };
                db.Permissions.Add(p);
                existingPerms[code] = p;
            }
        }
        await db.SaveChangesAsync(ct);

        // 2. System roles + role→permission map -------------------------------
        var existingRoles = await db.AdminRoles.Select(r => r.Code).ToListAsync(ct);
        foreach (var (code, name, description, permCodes) in Roles)
        {
            if (existingRoles.Contains(code))
            {
                continue;
            }
            var role = new AdminRole
            {
                Code = code,
                Name = name,
                Description = description,
                IsSystem = true,
                CreatedAt = now,
            };
            foreach (var pc in permCodes)
            {
                role.RolePermissions.Add(new RolePermission { Permission = existingPerms[pc] });
            }
            db.AdminRoles.Add(role);
        }
        await db.SaveChangesAsync(ct);

        // 3. Platform settings ------------------------------------------------
        var existingSettings = await db.Settings.Select(s => s.KeyName).ToListAsync(ct);
        foreach (var (key, value, group, label) in Settings)
        {
            if (!existingSettings.Contains(key))
            {
                db.Settings.Add(new Setting
                {
                    KeyName = key,
                    Value = value,
                    Group = group,
                    Label = label,
                    UpdatedAt = now,
                });
            }
        }
        await db.SaveChangesAsync(ct);

        // 4. Bootstrap Super Admin -------------------------------------------
        const string adminEmail = "admin@epic-world.com";
        var hasAdmin = await db.Users.IgnoreQueryFilters().AnyAsync(u => u.Role == AccountRole.Admin, ct);
        if (!hasAdmin)
        {
            var password = string.IsNullOrWhiteSpace(bootstrapAdminPassword)
                ? "ChangeMe123!" // dev default — override via Bootstrap:AdminPassword
                : bootstrapAdminPassword;

            var admin = new User
            {
                PublicId = Guid.NewGuid(),
                Name = "Platform Owner",
                Email = adminEmail,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(password, workFactor: 11),
                Role = AccountRole.Admin,
                Status = AccountStatus.Active,
                EmailVerifiedAt = now,
                CreatedAt = now,
                UpdatedAt = now,
            };
            db.Users.Add(admin);
            await db.SaveChangesAsync(ct);

            var superRole = await db.AdminRoles.FirstAsync(r => r.Code == "SUPER_ADMIN", ct);
            db.UserAdminRoles.Add(new UserAdminRole
            {
                UserId = admin.Id,
                AdminRoleId = superRole.Id,
                AssignedAt = now,
            });
            await db.SaveChangesAsync(ct);
        }
    }

    // --- Reference data (mirrors the Angular Permission map) -----------------
    private static readonly (string Code, string Description)[] Permissions =
    {
        ("bookings.view", "View bookings"),
        ("bookings.manage", "Confirm/cancel/edit bookings"),
        ("bookings.refund", "Issue refunds"),
        ("customers.view", "View customers"),
        ("customers.manage", "Manage customers (points/tier/suspend)"),
        ("agents.view", "View agents"),
        ("agents.manage", "Approve/reject/suspend/tier agents"),
        ("tiers.manage", "Manage discount tiers"),
        ("deposits.view", "View deposits & wallet"),
        ("deposits.manage", "Approve top-ups, adjust wallets"),
        ("promos.manage", "Manage promotions & promo codes"),
        ("catalog.manage", "Manage catalog/content"),
        ("inquiries.view", "View inquiries"),
        ("inquiries.manage", "Respond/assign/close inquiries"),
        ("notifications.send", "Send notifications/broadcasts"),
        ("payments.view", "View payments"),
        ("reports.view", "View finance reports"),
        ("audit.view", "View audit log"),
        ("admins.manage", "Manage admin users & RBAC"),
        ("settings.manage", "Manage platform settings"),
    };

    private static readonly (string Code, string Name, string Description, string[] Permissions)[] Roles =
    {
        ("SUPER_ADMIN", "Super Admin", "Everything, incl. admin management, settings and RBAC.",
            Permissions.Select(p => p.Code).ToArray()),
        ("OPERATIONS", "Operations", "Bookings, refunds/cancellations, customers, inquiries.", new[]
        {
            "bookings.view", "bookings.manage", "customers.view", "customers.manage",
            "inquiries.view", "inquiries.manage", "notifications.send", "payments.view",
        }),
        ("FINANCE", "Finance", "Deposits, wallet, payments, refunds, reports.", new[]
        {
            "bookings.view", "bookings.refund", "deposits.view", "deposits.manage",
            "payments.view", "reports.view", "audit.view",
        }),
        ("AGENT_MANAGER", "Agent Manager", "Agent approvals, discount tiers, suspensions.", new[]
        {
            "agents.view", "agents.manage", "tiers.manage",
        }),
        ("CONTENT_EDITOR", "Content Editor", "Tours, destinations, blog, banners, promo codes.", new[]
        {
            "catalog.manage", "promos.manage", "notifications.send",
        }),
        ("SUPPORT", "Support", "Read-only + respond to inquiries.", new[]
        {
            "bookings.view", "customers.view", "inquiries.view", "inquiries.manage",
        }),
    };

    private static readonly (string Key, string Value, SettingGroup Group, string Label)[] Settings =
    {
        ("company_name", "Epic World Travel & Tours", SettingGroup.Platform, "Company name"),
        ("support_email", "support@epic-world.com", SettingGroup.Platform, "Support email"),
        ("default_currency", "MMK", SettingGroup.Platform, "Currency"),
        ("gov_tax_percent", "7", SettingGroup.Pricing, "Government tax %"),
        ("airline_tax_per_pax", "15000", SettingGroup.Pricing, "Airline tax per pax"),
        ("convenience_fee", "5000", SettingGroup.Pricing, "Convenience fee"),
        ("flag_agent_registration", "1", SettingGroup.Flags, "Agent registration enabled"),
        ("flag_wallet_enabled", "1", SettingGroup.Flags, "Agent wallet enabled"),
        ("flag_maintenance_mode", "0", SettingGroup.Flags, "Maintenance mode"),
    };
}
