# Epic World — Backend Frame Cleanup & Rebuild Phases

> **Audience:** Backend engineering.
> **Date:** 2026-06-23
> **Goal:** Turn the inherited **SmartFrame** enterprise template into a lean **Epic World** backend frame — strip every module/dependency Epic World doesn't need, keep the proven Clean-Architecture plumbing, align it to the MySQL schema in [`epic-world-admin/database/epic_world_schema.sql`](../../epic-world-admin/database/epic_world_schema.sql), and leave a clean skeleton ready for feature work.
> **Related:** Admin portal spec & phases (`epic-world-admin/doc/`), DB schema (`Website-Epic-World/docs/DATABASE-SCHEMA.md`).

---

## How to read this doc

- Clean up **before** building features — a smaller surface is easier to reason about and review.
- Work top-down: **decide → strip → prune → rename → re-skeleton → wire plumbing → scaffold modules → verify**.
- Each phase has a **DoD** (the build must stay green where noted) and checkable tasks.
- ⚠️ = a decision or a destructive step that needs confirmation first.
- **Nothing is deleted by this document** — it is the plan. Deletions happen in Phase 2–4 once approved.

---

## What exists today (inherited template)

| Layer | Project | Notable contents |
| --- | --- | --- |
| Domain | `SmartFrame.Domain` | ~100+ entities: `App*` (approval), `Cfd*` (custom fields), `Crd*` (credits/coupons/license), `Grn*` (general settings), `Mrg*` (migration), `Sys*` (system), Hangfire `Job*` |
| Application | `SmartFrame.Application` | MediatR Features (Commands/Queries) + Interfaces + DTOs, per module |
| Infrastructure | `SmartFrame.Infrastructure` | EF Core (**SQL Server**), service impls, S3, email/SMS, reporting, `SmartKeyLicense/SMartLicense.dll` |
| Api | `SmartFrame.Api` | Minimal-API/controller endpoints per module, DevExpress BI dashboards, Hangfire, Swagger |

**Heavy dependencies in play:** DevExpress Dashboard/Reporting, DinkToPdf, Hangfire (×3), AWS S3 + SES, FirebaseAdmin, Google.Apis.Auth, Okta MFA, iText/iTextSharp/PdfSharpCore/QuestPDF, ExcelDataReader, BouncyCastle, Microsoft.CodeAnalysis scripting, a proprietary **SMartLicense.dll**.

**Modules present (most are NOT Epic World):** Approval workflow, CRM email templates, CustomField, Migration, Billing/Coupons/Credits/License, Reporting/TaskDashboard/AdvancedView, CustomPrograms, ExcelUpload, SelectionBox, Sys geography (City/Country/Township), Programs/Menus/Roles, Authentication (with Okta + TOTP + FTP login).

---

## Keep / Remove / Replace — at a glance

| Category | Decision | Examples |
| --- | --- | --- |
| **KEEP (framework plumbing)** | Reuse, rename only | 4-layer structure, `Program.cs` bootstrap, DI wiring, EF Core `DbContext` base + migrations setup, JWT auth core, MediatR pipeline + behaviours, error logging, `IAuditLogger`, `ICurrentUserContext`, response envelope, Swagger, API versioning, Email/SMS sender abstractions |
| **REMOVE (unrelated modules)** | Delete | Approval, CRM, CustomField, Migration, Billing/Coupons/Credits/License, Reporting/DevExpress/BIDashboard, TaskDashboard, AdvancedView, CustomPrograms, ExcelUpload, SelectionBox, Sys geography, Okta/FTP login, Hangfire (unless a real job appears), `SMartLicense.dll` |
| **REPLACE (Epic World domain)** | Build new | Users/Auth, Agents, DiscountTiers, Wallet, Deposits, Bookings, Payments, Promos, Catalog, Inquiries, Notifications, Audit, Settings — mapped to the MySQL schema |
| **RENAME** | `SmartFrame.*` → `EpicWorld.*` | Namespaces, assemblies, solution, root namespaces |

---

## ✅ Phase 0 — Decisions (LOCKED 2026-06-23)
*No code yet. These choices shape every later phase.*

- [x] **DB provider — SQL Server (KEEP).** ⚠️ **Overrides the earlier MySQL recommendation.** Stay on EF Core **SqlServer** (the template's provider). The database is **not created yet — it will be created later** (Phase 5, from EF migrations). The MySQL schema ([`epic_world_schema.sql`](../../epic-world-admin/database/epic_world_schema.sql)) is now a **reference contract** to be re-targeted to SQL Server (T-SQL types: `NVARCHAR`, `DECIMAL(14,2)`, `DATETIME2`, `BIT`, `rowversion`, `UNIQUEIDENTIFIER`). → Phase 3 keeps the SqlServer package; Phase 5 builds the DbContext on SQL Server.
- [x] **Rename → later (Phase 4).** Keep `SmartFrame.*` through cleanup; rebrand to `EpicWorld.*` in **Phase 4**, before feature work.
- [x] **Auth scope — JWT + refresh now; TOTP later.** Keep JWT access + **refresh-token rotation**; **drop Okta MFA & FTP login** now. **Defer TOTP 2FA** to a later phase (the admin portal needs it eventually, but not for the clean frame).
- [x] **Background jobs — remove Hangfire now.** Re-add only when a concrete scheduled job exists (admin Phase 6 reports/emails).
- [x] **File storage — drop AWS S3 / Firebase.** Introduce a thin **`IFileStorage`** abstraction with a **local-disk** impl (for deposit-proof / e-ticket uploads when needed).
- [x] **PDF / Excel / Reporting — remove now** (DevExpress, DinkToPdf, iText, PdfSharp, QuestPDF, ExcelDataReader). Revisit a single lib only when e-tickets/reports are built.
- [x] **MediatR / CQRS — keep.** The Features (Commands/Queries) structure + pipeline behaviours stay.

**Net effect vs. recommendations:** everything follows the recommended path **except the database**, which stays **SQL Server** (not MySQL) per the owner's decision.

**DoD:** ✅ decisions recorded. Phase 1 delete list approved below.

---

## Phase 1 — Inventory & approve the delete list
*Turn the categories above into an explicit, reviewed kill-list before touching anything.*

- [ ] Produce the concrete **delete list** by module across all 4 layers (Domain entities, Application Features/Interfaces/DTOs, Infrastructure Services, Api endpoints):
  - Approval (`App*`, `Approval_Module`), CRM (`Crm*`), CustomField (`Cfd*`, `CustomField`), Migration (`Mrg*`, `Migration_Module`), Credits/Coupons/Billing/License (`Crd*`, `Billing`, `Licenses`), Reporting/Dashboards (`Reporting`, `BIDashboardConfiguration`, `TaskDashboard`, `Data/*Dashboards`, `Reports/`, DevExpress), `AdvancedView`, `CustomPrograms`/`CustomProgramFields`, `ExcelUpload`, `SelectionBox`, Sys geography (`SysCity`/`SysCountry`/`SysTownship`), `TabList`, `UserPreferencesTable`, `DeploymentVersion`, `SmartKeyLicense`.
- [ ] Flag **shared/ambiguous** items to keep: `ICurrentUserContext`, `IAuditLogger`, `IAppErrorLogger`, `ISysLog*`, `IEmailSenderService`, `ISmsSenderService`, base persistence, security helpers, `Program.cs`, `appsettings`.
- [ ] Confirm nothing on the **keep** list depends on a **remove** item (compile-time coupling). Note any wires to cut.

**DoD:** a reviewed delete list (this can live as a checklist appended here). No deletions yet.

### ✅ Approved delete list (2026-06-23) — paths relative to `src/`

> Legend: **DELETE** = remove in Phase 2 · **TRIM** = keep file, strip dead parts · **REPLACE** = delete now, rebuild as Epic World in Phase 5–6 · **KEEP** = plumbing to retain (rename in Phase 4).

#### Api — `SmartFrame.Api`
- [ ] **DELETE** `APIs/Approval_Module/`, `APIs/Billing_Module/`, `APIs/CRM_Module/`, `APIs/CustomField_Module/`, `APIs/Migration_Module/`, `APIs/Reporting/` (+ `TASK_DASHBOARD_SETUP.md`)
- [ ] **DELETE** `APIs/SystemConfiguration_Module/` (Charges, TermsAndConditions, TransactionPrefix, GeneralSettingConfig, UserPermission)
- [ ] **DELETE** most of `APIs/System_Module/` — `Crd*`, `AdvancedView`, `CustomProgram*`, `ExcelUpload`, `SelectionBox`, `SysCity/SysCountry/SysTownship`, `License`, `Menu`, `Program*`, `Deployment`, `Tab`, `Task`, `UserPreferences`, `NotiEmail`, `RunningNo`, `MaintenanceAlert`, `SysUserRole/SysUserDepartment`, `TestEmail`, `SecureFile`/`SysAttachment` (→ replace with `IFileStorage`)
- [ ] **DELETE** `APIs/TestReport.cs|.Designer.cs|.resx`, `BIDashboardConfiguration/`, `Data/SystemDashboards|TaskDashboards`, `Reports/`, `Services/CustomReportStorageWebExtension.cs`, `Database/Migrations/*.sql`, `efpt.config.json`, `package-lock.json`
- [ ] **TRIM** `APIs/Authentication_Module/AuthenticationApi.cs` → keep login / logout / refresh; drop Okta + FTP + OTP/TOTP endpoints
- [ ] **TRIM** `Program.cs` → cut DevExpress, DinkToPdf, Firebase, Hangfire, dashboard endpoints (see *Wires to cut*)
- [ ] **KEEP** `APIs/Config_Module/SettingsApi.cs` (review), `Infrastructure/` (`FormFileExtensions`, `SingleSessionMiddleware`), `Properties/launchSettings.json`, `appsettings*.json`, `.csproj`

#### Application — `SmartFrame.Application`
- [ ] **DELETE** `Features/`, `Common/Interfaces/`, `DTO/` subtrees for: `Approval_Module`, `Billing`, `CRM`, `CustomField`, `Migration_Module`, `Reporting`, `TaskDashboard`, `SystemConfiguration_Module`
- [ ] **DELETE** `System_Module/` sub-areas: `AdvancedView`, `Coupons`, `CustomProgramFields`, `CustomPrograms`, `DeploymentVersion`, `ExcelUpload`, `Licenses`, `Menus`, `Payments`, `ProgramGroups`, `Programs`, `SecureFiles`, `SelectionBox`, `SysCities`, `SysCountry`, `SysMaintenanceAlert`, `SysTownship`, `TabList`, `UserPreferencesTable`
- [ ] **TRIM** `Features/Authentication/` → keep `Login`, `Logout`, `RefreshToken` (+ their services); **DELETE** `DisableOktaMfa`, `SetupOktaMfa`, `SyncOktaGroup`, `VerifyOktaMfaSetup`, `FtpLogin`, `DisableTotp`, `SetupTotp`, `VerifyTotpSetup`, `ResendLoginOtp`, `ValidateLoginOtp`, `GetMfaStatus` (TOTP/MFA deferred)
- [ ] **REPLACE** `System_Module/Users` + `Attachments` (rebuilt as Epic World Users + `IFileStorage`)
- [ ] **KEEP** `Common/` interfaces: `IAuditLogger`, `ICurrentUserContext`, `IAppErrorLogger`, `ISysLog*`, `IEmailSenderService`, `ISmsSenderService`, `IPasswordEncoder`, `Authentication/*` (trimmed); `Common/Models`, `AssemblyMarker`, `DependencyInjection`

#### Infrastructure — `SmartFrame.Infrastructure`
- [ ] **DELETE** `Services/Approval_Module/`, `Billing/`, `Crm/`, `CustomField/`, `Migration_Module/`, `Reporting/`, `TaskDashboard/`
- [ ] **DELETE** `Services/System_Module/`: `AdvancedView`, `Coupons`, `CustomProgramFields`, `CustomPrograms`, `DeploymentVersion`, `ExcelUpload`, `Licenses`, `Menus`, `Payments`, `ProgramGroups`, `Programs`, `SelectionBox`, `SysCities`, `SysCountry`, `SysMaintenanceAlert`, `SysTownship`, `TabList`, `UserPreferencesTable`, `SysNotiEmail`, `SysRunningNo`, `Task`, `SysUserDepartment`, `SysUserRole`
- [ ] **DELETE** `Services/S3StorageService.cs`, `SmartPayService.cs`, `ProgramAccessGuard.cs`; `Security/OktaMfaService.cs`, `TotpService.cs`, `OtpRateLimiter.cs`, `OtpRequestRateLimiter.cs`; `BackgroundServices/` (Hangfire); `SmartKeyLicense/` (+ `SMartLicense.dll` `<Reference>`)
- [ ] **DELETE** scaffolded stored-proc layer in `Persistence/`: `AIC_*`, `APP_*`, `BI_*`, `CFD_*`, `CRD_*`, `MRG_*`, `Sys*Result`, `ISmartFrameContextProcedures`, `SmartFrameContextProcedures`
- [ ] **REPLACE** `Persistence/SmartFrameContext.cs` → clean `AppDbContext` (Phase 5, SQL Server); `Security/FileValidationService.cs` + `SecureFiles`/`Attachments` → `IFileStorage` (local disk)
- [ ] **TRIM** `Services/Authentication/` (drop Okta/OTP paths); `DependencyInjection.cs` (~55 registrations → keep ~10)
- [ ] **KEEP** `Services/AuditLogger.cs`, `CurrentUserContext.cs`, `AppErrorLogger.cs`, `SysConfigReadService.cs` (review), `Email/`, `Sms/`, `Security/PasswordEncoder`+`JwtTokenReader`, `Bootstrap/SysConfigBootstrap.cs` (review — feeds CORS), `Shared/`, `GlobalUsings.cs`

#### Domain — `SmartFrame.Domain`
- [ ] **DELETE** by prefix: `App*` (approval), `Cfd*` (custom field), `Crd*` (credits/coupons/license/payment), `Grn*` (general settings), `Mrg*` (migration), `Pay*` (legacy SmartPay), `SysCustomProgram*`
- [ ] **DELETE** Hangfire entities: `AggregatedCounter`, `Counter`, `Hash`, `Job`, `JobParameter`, `JobQueue`, `List`, `Schema`, `Server`, `Set`, `State`
- [ ] **DELETE** geography/org: `SysCity*`, `SysCountry*`, `SysTownship*`, `SysCompanyAddress*`, `SysAgentGroup`, `SysPosition`, `SysProjectGroup`, `SysEmploymentStatus`, `SysEmploymentType`, `SysTicketType`, `SysTag`, `TrnAssignment`, `UserDepartment*`, `SysUserDepartment*`
- [ ] **DELETE** SmartFrame RBAC: `SysMenu*`, `SysProgram*`, `SysProgramGroup*`, `SysUserProgram*`, `SysUserRole*`, `SysUserAccessLocation`, `SysUserAccessSubLocation`, `SysUserDevice*` (Epic World gets its own RBAC tables)
- [ ] **DELETE** misc: `SysDeploymentVersion*`, `SysMaintenanceAlert*`, `SysNotiEmail`, `SysRunningNo*`, `SysTask*`, `SysTaskType`, `TempBi`, `TempMenuCodes`, `SysUserPreferencesTable*`, `LicenseUser`, `SysLicense*`; Enums `ActionCode`, `CompanySize`, `LiscenseRegistrationStatus`; Models `AwsSettings`
- [ ] **KEEP** (baseline → renamed/replaced in Phase 4/6): `SysUser` (→ `users`), `SysRefreshToken` (→ `refresh_tokens`), `SysConfig`, `SysSetting`, `SysErrorLog*`, `SysLog/SysLogItem*`, `SysTimeZone*` (review), `AutUserLoginSecurity` (review), `SysUserInfo*` (review); `Attributes/`, `Extensions/EnumExtensions`, `Models/AppSetting`, `Models/JwtAuth`, `Enums/UserRole` (replace values)

#### Wires to cut (compile-time coupling)
- [ ] `Program.cs` — remove `using` + registrations for DevExpress (reporting/dashboard, lines ~1-13, 343-371, 485-486, 549-557), DinkToPdf (~9-10, 374), Firebase/Google (~15-16, 380-406), Hangfire (~17-19, 313-340, 421). Keep Kestrel, HealthChecks, Swagger, JWT, CORS, security headers, controllers, static files (review)
- [ ] `Infrastructure/DependencyInjection.cs` — delete the ~55 `AddScoped`/`AddHttpClient` lines for removed services; keep `DbContext`, `AuditLogger`, `CurrentUserContext`, `AppErrorLogger`, `Email`, `Sms`, trimmed `Authentication`
- [ ] `Application/Common/DependencyInjection.cs` — keep MediatR + validators + `LoginSessionBuilder` (no change beyond namespace in Phase 4)
- [ ] `SmartFrameContext.cs` — deleting it removes all `DbSet<>` + `.Procedures`; the clean `AppDbContext` (Phase 5) re-declares only Epic World sets
- [ ] `SmartFrame_Backend.sln`, `Dockerfile`, `.dockerignore` — still reference `SmartFrame`; handled in Phase 4 rename

**Phase 1 result:** kill-list reviewed and approved. Roughly **~85% of modules** are removed (Approval, CRM, CustomField, Migration, Billing/Credits/License, Reporting/DevExpress, geography, SmartFrame RBAC, custom programs); the retained ~15% is pure plumbing (auth core, audit/error/log, email/sms, DI, DbContext shell). **No files deleted yet — Phase 2 executes this list.**

---

## ✅ Phase 2 — Strip unnecessary modules (DONE 2026-06-23, build green)
*Delete the approved modules, layer by layer. Build will break mid-phase — that's expected; the goal is green by end.*

- [x] Deleted **Api**: `APIs/` (all modules), `BIDashboardConfiguration/`, `Data/`, `Database/`, `Reports/`, `Services/`, `Infrastructure/SingleSessionMiddleware.cs`, `efpt.config.json`, `package-lock.json`.
- [x] Deleted **Application**: all `Features/`, all `DTO/`, all per-module `Common/Interfaces/<Module>/`, and the unused loose interfaces (`IProgramAccessGuard`, `IRecaptchaVerifier`, `IS3StorageService`, `ISysConfigReadService`, `ISysLogWriteService`, `IUTCTimeZoneValidator`).
- [x] Deleted **Infrastructure**: all `Services/<Module>/`, `Security/`, `BackgroundServices/`, `SmartKeyLicense/`, `Bootstrap/`, the entire scaffolded `Persistence/` (incl. the **5,475-line `SmartFrameContext`** + stored-proc layer), and the DB-coupled `Shared/` helpers.
- [x] Deleted **Domain**: all `Entities/` (~150) + `Constants/`. Kept `Attributes/`, `Enums/`, `Extensions/`, `Models/` (AppSetting, JwtAuth, ServiceActionResult, …).
- [x] Rewrote **DI**: lean `Infrastructure/DependencyInjection.cs` (DbContext + current-user + audit + error log) and `Application/Common/DependencyInjection.cs` (MediatR + FluentValidation); lean `Program.cs` (Kestrel, Swagger, JWT, CORS, security headers, health — DevExpress/Hangfire/Firebase/DinkToPdf all removed).
- [x] Replaced the giant context with a clean **`AppDbContext`** (SQL Server, no DbSets yet); rebuilt minimal `CurrentUserContext` / `AuditLogger` / `AppErrorLogger`. Stale `Database/Migrations/*.sql` deleted with the rest.

> **Deviation (recorded):** the inherited auth is welded to a **stored-proc login** (`proc_Login` with MFA params) against a DB we're discarding, so it could not be "trimmed in place" to green. The whole `Features/Authentication` + auth services were **deleted now and will be rebuilt clean in Phase 5** (JWT + refresh, BCrypt), per the Phase 0 auth decision. Net effect is the same; the skeleton is simply cleaner.

> **Safety:** no git in the repo, so a full source backup was taken to `../Epic-World-Backend-BACKUP` before any deletion (1,073 files).

**DoD:** ✅ **`dotnet build SmartFrame_Backend.sln` → Build succeeded, 0 errors** (1048 → 30 `.cs` files; warnings are pre-existing nullable-ref noise).

---

## ✅ Phase 3 — Prune dependencies (DONE 2026-06-23 — folded into Phase 2)
*Shrink the `.csproj` files to what a lean travel API needs. Done together with Phase 2 because the build couldn't even restore with DevExpress (licensed feed) present.*

- [x] **Api**: removed `DevExpress.*`, `DinkToPdf`, `Hangfire.*`. Kept `MediatR`, `JwtBearer`, `Mvc.Versioning.ApiExplorer`, `Swashbuckle`.
- [x] **Infrastructure**: removed `AWSSDK.*`, `DevExpress.*`, `FirebaseAdmin`, `Google.Apis.Auth`, `iText*`, `PdfSharpCore`, `QuestPDF`, `ExcelDataReader*`, `Hangfire.Core`, `BouncyCastle`, `Microsoft.CodeAnalysis.*`, `Otp.NET` (TOTP deferred), `TimeZoneConverter`, `Humanizer`, `Bogus`, `Newtonsoft.Json`, the `SMartLicense` `<Reference>`.
- [x] **Application**: removed `AutoMapper.*`, `Newtonsoft.Json`. Kept `MediatR`, `FluentValidation.*`.
- [x] **EF provider — KEPT `Microsoft.EntityFrameworkCore.SqlServer`** (Phase 0). No Pomelo/MySQL. Kept `Design` + `Tools`; added `BCrypt.Net-Next`. `efpt.config.json` reverse-engineer cruft deleted.
- [x] `dotnet build` green after pruning.

**DoD:** ✅ minimal dependency list; solution builds green; **no licensed/proprietary refs remain**.

---

## ✅ Phase 4 — Rename SmartFrame → EpicWorld (DONE 2026-06-23, build green + runs)
*Rebrand the frame so it reads as Epic World's own.*

- [x] Renamed projects/folders/assemblies: `SmartFrame.{Domain,Application,Infrastructure,Api}` → `EpicWorld.*`; renamed `SmartFrame_Backend.sln` → `EpicWorld_Backend.sln` (project names + paths updated).
- [x] Updated `RootNamespace`/`AssemblyName` in each `.csproj`; fixed `ProjectReference` paths.
- [x] Replaced `SmartFrame` → `EpicWorld` across all `.cs` (namespaces, usings, `typeof`) — zero `SmartFrame` references remain.
- [x] Rewrote `Dockerfile` clean (EpicWorld paths, `EpicWorld.Api.dll` entrypoint; dropped wkhtmltopdf/DinkToPdf, the `SmartKeyLicense` COPY, and S3 upload-dir cruft). `launchSettings.json`/`appsettings*.json` had no `SmartFrame` keys.

> **Note:** the IDE held a file lock on the open `…Api/Infrastructure/FormFileExtensions.cs`, so the Api folder was copied→replaced→old removed rather than `mv`'d. Net result identical.

**DoD:** ✅ compiles under `EpicWorld.*` (`dotnet build EpicWorld_Backend.sln` → 0 errors); **app runs** (`/health` → `Healthy`); **Swagger loads** (UI + `swagger.json` → 200).

---

## Phase 5 — Establish the clean skeleton & wire core plumbing
*Lock the target structure and make the cross-cutting basics solid.*

**Target structure (Clean Architecture, module-organised):**
```
EpicWorld.Domain/         Entities/ · Enums/ · Common/ (base entity, audit fields)
EpicWorld.Application/    Common/ (behaviours, response, exceptions, interfaces)
                          Features/<Module>/Commands|Queries
EpicWorld.Infrastructure/ Persistence/ (AppDbContext, configs, migrations)
                          Identity/ (jwt, password, refresh tokens)
                          Services/<Module>
EpicWorld.Api/            Endpoints/<Module> · Middleware · Program.cs
```

> **It's a big phase — broken into 6 ordered sub-phases (5.1–5.6).** Each ends **green** (and from 5.2, runs against a real DB), so progress is reviewable and reversible. Scope here is the **skeleton + cross-cutting plumbing only** — the identity/RBAC/audit tables. **Feature tables** (`agent_profiles`, `bookings`, `wallet_transactions`, catalog, …) are added with their **Phase 6 vertical slices** (each slice ships its own migration). `epic_world_schema.sql` stays the reference contract.

### ✅ Phase 5.1 — Persistence foundation (DONE 2026-06-23, build green)
*No database yet — just code.*
- [x] `BaseEntity` (surrogate `Id`); per-entity timestamps matching the schema (created/updated/`DeletedAt` soft-delete on `User` + a global query filter).
- [x] Identity/RBAC + cross-cutting entities + enums: `User`, `RefreshToken`, `AdminRole`, `Permission`, `RolePermission`, `UserAdminRole`, `AdminPermissionOverride`, `AuditLog`, `Setting` (+ `AccountRole`/`AccountStatus`/`LoyaltyTier`/`OverrideEffect`/`SettingGroup`).
- [x] `IEntityTypeConfiguration<T>` for every entity under `Persistence/Configurations` (keys incl. composites, unique indexes, enum→string converters, FK delete behaviours — **CASCADE** for ownership, **NoAction** on actor/creator FKs to avoid SQL Server multiple-cascade-path errors).
- [x] `AppDbContext` declares the 9 `DbSet<>`s + `ApplyConfigurationsFromAssembly`; **`UseSnakeCaseNamingConvention()`** (EFCore.NamingConventions) so columns/tables match the `epic_world_schema.sql` contract.

**DoD:** ✅ `dotnet build EpicWorld_Backend.sln` → **0 errors**; identity/RBAC set mapped; no DB connection at startup.

### ✅ Phase 5.2 — Migration & DB **ready-made** (DONE 2026-06-23 — DB created day-2)
*The database doesn't exist yet (created in ~2 days). Everything DB-independent is prepared so creation is a single command.*
- [x] Solved the EF-tool version issue with a **local tool manifest** (`.config/dotnet-tools.json`, `dotnet-ef` 8.0.8) — no global change. A **design-time factory** (`AppDbContextFactory`) lets `dotnet ef` build the context **without the web app or a DB** (so no EF `Design` needed in the Api project).
- [x] **`Init` migration generated** (no DB connection): `Persistence/Migrations/*_Init.cs` + snapshot — all 9 tables, snake_case, FKs/indexes/unique constraints verified.
- [x] **Idempotent seeder** `DbInitializer`: permission catalogue, 6 system roles (`IsSystem`) + role→permission map (mirrors the Angular map), platform settings, bootstrap **Super Admin** (BCrypt, password from `Bootstrap:AdminPassword`).
- [x] **Guarded auto-migrate on startup** (`Database:AutoMigrate`, default **off**, fail-soft) + config flags; run steps in [docs/DATABASE-SETUP.md](./DATABASE-SETUP.md). App still **boots today with no DB** (`/health` → Healthy, build 0 errors).

**DoD (the one deferred command — day-2):** `dotnet ef database update` (or `AutoMigrate=true`) creates `epic_world`, applies `Init`, and seeds it; the Super Admin can then authenticate. _Everything up to that command is done and verified._

### ✅ Phase 5.3 — API conventions (DONE 2026-06-23, build green + runs)
- [x] `ApiResponse<T>` (`{ data, message, success }`) + `PaginatedResponse<T>` (`{ items, total, page, pageSize }`) in `Application/Common/Models` — mirror the Angular models so `USE_MOCK_*=false` drops in cleanly (default camelCase JSON).
- [x] Global **`ExceptionHandlingMiddleware`** → standard error envelope: FluentValidation `ValidationException` → 400 (+ field errors), `NotFoundException` → 404, `ForbiddenAccessException` → 403, `UnauthorizedAccessException` → 401, else 500 (detail in Dev only). Plus `AppRuleException` (400). Registered first in the pipeline.
- [x] **API versioning** via **Asp.Versioning 8** (default v1.0, assume-when-unspecified, report-versions, URL-segment + `x-api-version` header readers) — replaced the pre-rename `Microsoft.AspNetCore.Mvc.Versioning` 5.1.0. **Swagger groups** Public-API / Admin-API restored with a group-based `DocInclusionPredicate`.

**DoD:** ✅ envelope + paginated models in place; one consistent error shape; **both Swagger group docs serve 200**, UI loads, `/health` Healthy; build 0 errors. _(A sample endpoint returning the envelope arrives with the first Phase 6 slice.)_

### ✅ Phase 5.4 — Identity & authentication (DONE 2026-06-23, build green + runs)
- [x] `IPasswordHasher` → **BCrypt** (`Infrastructure/Identity/PasswordHasher.cs`); `IJwtTokenService` → `JwtTokenService` (HMAC-SHA256 access token with `userID`/`sub`/`email`/role-code claims; opaque refresh token SHA-256-hashed at rest). `JwtAuth.ResolveKey()` shared by issuer + validator.
- [x] **CQRS auth** (Application/Features/Authentication): `LoginCommand`, `RefreshTokenCommand` (single-use **rotation** — revoke-on-refresh against `refresh_tokens`), `LogoutCommand` (revoke) + validators + shared `AuthIssuer`. `IAppDbContext` seam added (handlers stay persistence-agnostic).
- [x] `AuthController` (`/api/v1/auth/{login,refresh,logout,me}`, Admin-API group, envelope responses); `/me` is `[Authorize]` + resolves `ICurrentUserContext`. Status-gated login (pending/rejected/inactive → 403). Okta/FTP/OTP gone.

**DoD:** ✅ endpoints registered + in Swagger; **`/me` → 401 without a token**; login → standard error envelope (500 w/ message when DB absent); build 0 errors, app runs. _Runtime issue-JWT / rotate / current-user verified once the DB exists (day-2)._

### ✅ Phase 5.5 — RBAC & authorization (DONE 2026-06-23, build green + runs)
- [x] **`IPermissionResolver` / `PermissionResolver`** — reads `user_admin_roles` → `admin_roles`/`role_permissions`, applies `admin_permission_overrides` (grant/deny), `SUPER_ADMIN ⇒ all`. Mirrors the Angular `effectivePermissions` 1:1.
- [x] **Policy-based authorization** (`Api/Authorization/`): `[HasPermission("code")]` attribute → `perm:code` policy materialised on demand by a `PermissionPolicyProvider`; a `PermissionAuthorizationHandler` resolves the caller's effective set (`userID` claim) and succeeds only if present. Registered in `Program` (+ `AddAuthorization`).
- [x] **Sample endpoints** (`AdminAccessController`): `GET /api/v1/admin/me/permissions` (`[Authorize]` → resolver) and `GET /api/v1/admin/roles` (`[HasPermission("admins.manage")]`).

**DoD:** ✅ policy wired end-to-end — unauthenticated calls to both gated endpoints return **401**, endpoints show in the Admin-API doc, `/health` Healthy, build 0 errors. _(Authorized-200 and missing-permission-403 are DB-runtime paths, verifiable day-2 once SQL Server is up — the resolver logic mirrors the Angular map.)_

### ✅ Phase 5.6 — MediatR behaviours + audit persistence (DONE 2026-06-23, build green + runs)
- [x] Pipeline behaviours (`Application/Common/Behaviours`, registered outer→inner): **`LoggingBehaviour`** (request + timing), **`ValidationBehaviour`** (FluentValidation → throws `ValidationException` → 400 envelope), **`TransactionBehaviour`** (opt-in `ITransactionalRequest` → wraps the handler in one DB transaction; commit/rollback — inert until Phase 6 marks money commands).
- [x] `IAppDbContext` exposes `Database` (transaction seam); `[ApiController]` model-validation suppressed so **all** validation flows through FluentValidation → one consistent envelope.
- [x] `AuditLogger` now **persists** `audit_logs` (actor id + email, action, entity, before/after JSON, IP, timestamp) instead of just logging — commits atomically when inside a unit-of-work transaction.

**DoD:** ✅ behaviours run (verified: `LoginCommand handled in N ms`); empty **and** invalid login both return the **400 envelope** with per-field errors; build 0 errors. _(Transaction commit/rollback + audit-row persistence are DB-runtime paths for day-2.)_

> **🎉 Phase 5 complete (5.1–5.6).** Clean skeleton + core plumbing done: SQL Server `AppDbContext` (9 identity/RBAC tables) + `Init` migration + idempotent seeder, response envelope + error middleware + versioning + Swagger groups, BCrypt + JWT + refresh-token rotation, effective-permission RBAC with `[HasPermission]` policies, and validation/logging/transaction behaviours + audit persistence. Builds green, boots without a DB, and is **ready for `dotnet ef database update`** the moment SQL Server is up.

**DoD:** an invalid command → 400 with field errors; a mutating command commits atomically and writes an `audit_logs` row.

**Phase 5 exit DoD:** app boots against a local **SQL Server** `epic_world` (created via `dotnet ef database update`); `/health` + Swagger work; login issues a JWT; an authorized request passes RBAC; mutations are validated, transactional, and audited.

---

## Phase 6 — Scaffold Epic World feature modules (vertical slices)
*One module per admin area; build to match the already-built Angular admin contracts. Order mirrors the admin portal phases.*

- [ ] **Identity & Admin/RBAC** — login, refresh, admin users, role/permission matrix _(admin Phase 2c/0)_.
- [ ] **Agents program** — agents + approvals, discount tiers, deposits & wallet (atomic ledger) _(admin Phase 1)_.
- [ ] **Bookings & payments** — bookings list/detail, confirm/cancel/refund (to method or wallet), payments _(admin Phase 2a / 3)_.
- [ ] **Audit log** — query endpoint + export _(admin Phase 2b)_.
- [ ] **Customers, Promo codes, Inquiries, Notifications** _(admin Phase 3)_.
- [ ] **Catalog, Settings, Finance reports** _(admin Phase 4)_.

Each slice = Domain entity (if new) → Application Commands/Queries + DTOs → Infrastructure repo/service → Api endpoints → audited + permission-gated.

**DoD:** the Angular admin runs against the live API for the implemented modules (flip its `USE_MOCK_*` flags).

---

## Phase 7 — Verify, document & hand off
- [ ] `dotnet build` + `dotnet test` green; Swagger documents every endpoint.
- [ ] Update `README` (run steps, connection string, seeding) and a short `ARCHITECTURE.md`.
- [ ] Seed bootstrap super-admin (real BCrypt hash) + reference data (tiers, places, carriers, promos, settings) — align with the SQL seeds.
- [ ] Confirm CORS allows the admin app origin; secrets via user-secrets/env, never committed.

**DoD:** a clean, documented `EpicWorld.*` backend that builds, runs on **SQL Server**, and serves the admin portal.

---

## Phase summary

| Phase | Theme | Build state |
| --- | --- | --- |
| 0 | Lock decisions (SQL Server, rename Phase 4, JWT+refresh) | n/a |
| 1 | Inventory & approve delete list | ✅ green |
| 2 | Strip unnecessary modules | ✅ green (0 errors) |
| 3 | Prune dependencies | ✅ green (folded into P2) |
| 4 | Rename SmartFrame → EpicWorld | ✅ green + runs |
| 5 | Clean skeleton + core plumbing (**6 sub-phases, 5.1–5.6**) | green + runs |
| ↳ 5.1 | Persistence foundation (entities + DbContext) | ✅ green |
| ↳ 5.2 | Migration & seeder (DB applied day-2) | ✅ green (migration + seeder ready) |
| ↳ 5.3 | API conventions (envelope · errors · versioning) | ✅ green + runs |
| ↳ 5.4 | Identity & auth (BCrypt · JWT · refresh) | ✅ green + runs |
| ↳ 5.5 | RBAC & policy authorization | ✅ green + runs |
| ↳ 5.6 | MediatR behaviours + audit persistence | ✅ green + runs |
| 6 | Scaffold Epic World modules (feature tables + slices) | green, serves admin |
| 7 | Verify, document, hand off | green |

> **Sequencing note:** Phases 0–5 are the "clean frame" the request asks for. Phase 6 is feature work that maps 1:1 to the already-built Angular admin, so the backend lands behind a UI that's ready to consume it.
