# Epic World Backend — Database Setup (Phase 5.2)

> The backend is **ready-made**: the EF model, the `Init` migration, the seeder
> and the run wiring all exist. The database does **not** yet — when SQL Server
> is reachable, creating + seeding it is a single command.

## What's already in place
- **Entities + `AppDbContext`** for the identity/RBAC/audit/settings tables (Phase 5.1).
- **`Init` migration** — `src/EpicWorld.Infrastructure/Persistence/Migrations/*_Init.cs` (9 tables, snake_case). Generated from the model, no DB needed.
- **Design-time factory** — `AppDbContextFactory` lets `dotnet ef` run without the web app or a database.
- **Seeder** — `DbInitializer` (idempotent): permission catalogue, 6 system roles + map, platform settings, bootstrap **Super Admin** (BCrypt).
- **Local EF tool** — pinned in `.config/dotnet-tools.json` (run `dotnet tool restore` on a fresh clone).

## Day-2: when the database server is available

1. **Point the connection string** at your SQL Server (env var wins over `appsettings`):
   ```bash
   # LocalDB example
   setx ConnectionStrings__constring "Server=(localdb)\MSSQLLocalDB;Database=epic_world;Trusted_Connection=True;TrustServerCertificate=True;"
   ```

2. **Set the bootstrap admin password** (don't commit it):
   ```bash
   cd src/EpicWorld.Api
   dotnet user-secrets init
   dotnet user-secrets set "Bootstrap:AdminPassword" "<a-strong-password>"
   ```
   _(If unset, the seeder uses the dev default `ChangeMe123!` for `admin@epic-world.com` — change it immediately.)_

3. **Create + migrate the database** — pick one:
   ```bash
   # a) CLI (explicit)
   dotnet tool restore
   dotnet ef database update \
     --project src/EpicWorld.Infrastructure --startup-project src/EpicWorld.Infrastructure

   # b) On startup — flip the flag and just run the API
   #    (Database:AutoMigrate=true → app migrates + seeds on boot, fail-soft)
   dotnet run --project src/EpicWorld.Api
   ```

4. **Verify**: `GET /health` → `Healthy`; Swagger lists the API; the `epic_world`
   DB has the 9 tables seeded with roles/permissions/settings + the Super Admin.

## Adding more migrations (Phase 6 feature tables)
Each feature slice adds its entities, then:
```bash
dotnet ef migrations add <Name> \
  --project src/EpicWorld.Infrastructure --startup-project src/EpicWorld.Infrastructure \
  --output-dir Persistence/Migrations
```

## Notes
- `Database:AutoMigrate` defaults to **false**, so the API boots fine today with no DB.
- The migration is **MySQL-contract → T-SQL**: types are SQL Server (`nvarchar`, `bit`, `datetime2`); `epic_world_schema.sql` (admin repo) stays the reference.
- Enums persist as strings (`status`, `role`, `effect`, `group` lower-cased; `tier` PascalCase) to match the API contract.
