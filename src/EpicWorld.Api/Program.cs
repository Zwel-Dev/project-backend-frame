using System.Text;
using Asp.Versioning;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using EpicWorld.Api.Authorization;
using EpicWorld.Api.Middleware;
using EpicWorld.Application.Common;
using Microsoft.AspNetCore.Authorization;
using EpicWorld.Domain.Models;
using EpicWorld.Infrastructure;
using EpicWorld.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

// Don't advertise the server technology.
builder.WebHost.ConfigureKestrel(options => options.AddServerHeader = false);

// ---- Services ---------------------------------------------------------------
builder.Services.AddHealthChecks();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// Let FluentValidation (the MediatR ValidationBehaviour) own all validation so
// every 400 returns the same envelope — not the framework's ProblemDetails.
builder.Services.Configure<Microsoft.AspNetCore.Mvc.ApiBehaviorOptions>(
    options => options.SuppressModelStateInvalidFilter = true);

// API versioning (default v1.0; readable via URL segment or `x-api-version`).
builder.Services
    .AddApiVersioning(options =>
    {
        options.DefaultApiVersion = new ApiVersion(1, 0);
        options.AssumeDefaultVersionWhenUnspecified = true;
        options.ReportApiVersions = true;
        options.ApiVersionReader = ApiVersionReader.Combine(
            new UrlSegmentApiVersionReader(),
            new HeaderApiVersionReader("x-api-version"));
    })
    .AddMvc()
    // Make versioned routes visible to Swagger and substitute `v{version}` → `v1`
    // in the displayed path. No GroupNameFormat → keeps the audience grouping.
    .AddApiExplorer(options => options.SubstituteApiVersionInUrl = true);

builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.KnownNetworks.Clear();
    options.KnownProxies.Clear();
});

builder.Services.AddSwaggerGen(option =>
{
    option.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter 'Bearer' [space] and then your token.",
    });
    option.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });

    // Two audience groups; endpoints opt in via [ApiExplorerSettings(GroupName=…)].
    option.SwaggerDoc("Public-API", new OpenApiInfo { Title = "Epic World — Public API", Version = "v1" });
    option.SwaggerDoc("Admin-API", new OpenApiInfo { Title = "Epic World — Admin API", Version = "v1" });
    option.DocInclusionPredicate((docName, apiDesc) => (apiDesc.GroupName ?? "Public-API") == docName);
});

// Clean Architecture wiring.
builder.Services.AddInfrastructure(
    builder.Configuration,
    builder.Configuration.GetConnectionString("constring"));
builder.Services.AddApplication();

// Strongly-typed options.
builder.Services.Configure<AppSetting>(builder.Configuration.GetSection("AppSetting"));
builder.Services.Configure<JwtAuth>(builder.Configuration.GetSection("JwtAuth"));

// ---- Auth (JWT access + refresh-token rotation) -----------------------------
// Bind JwtAuth so validation here uses the SAME effective key as the issuer
// (JwtTokenService) — both call ResolveKey().
var jwt = builder.Configuration.GetSection("JwtAuth").Get<JwtAuth>() ?? new JwtAuth();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwt.Issuer,
            ValidAudience = jwt.Issuer,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.ResolveKey())),
            ClockSkew = TimeSpan.FromSeconds(30),
        };

        // Allow the token via HTTP-only cookie or Authorization header.
        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                if (context.Request.Cookies.TryGetValue("authToken", out var cookieToken))
                {
                    context.Token = cookieToken;
                }
                return Task.CompletedTask;
            }
        };
    });

builder.Services.AddHttpContextAccessor();

// Permission-based authorization: one dynamic policy per `[HasPermission(...)]`,
// resolved against the caller's effective permission set (RBAC, Phase 5.5).
builder.Services.AddAuthorization();
builder.Services.AddSingleton<IAuthorizationPolicyProvider, PermissionPolicyProvider>();
builder.Services.AddScoped<IAuthorizationHandler, PermissionAuthorizationHandler>();

// CORS for the Angular admin/site (origins go to config later).
const string CorsPolicy = "CorsPolicy";
builder.Services.AddCors(options =>
{
    options.AddPolicy(CorsPolicy, policy =>
        policy.WithOrigins(
                "http://localhost:4200", "http://127.0.0.1:4200",
                "http://localhost:5100", "http://127.0.0.1:5100")
            .AllowCredentials()
            .AllowAnyHeader()
            .AllowAnyMethod());
});

var app = builder.Build();

// ---- Database migrate + seed (opt-in, fail-soft) ----------------------------
// Off by default so the app boots even before the DB exists. Flip
// `Database:AutoMigrate=true` (or run `dotnet ef database update`) once SQL
// Server is reachable; failures here are logged, not fatal.
if (app.Configuration.GetValue<bool>("Database:AutoMigrate"))
{
    using var scope = app.Services.CreateScope();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    try
    {
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await DbInitializer.MigrateAndSeedAsync(db, app.Configuration["Bootstrap:AdminPassword"]);
        logger.LogInformation("Database migrated and seeded.");
    }
    catch (Exception ex)
    {
        logger.LogWarning(ex, "Database unavailable — skipped migrate/seed; the app still starts.");
    }
}

// ---- Pipeline ---------------------------------------------------------------
// First in line so it wraps every downstream error in the standard envelope.
app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment() ||
    app.Environment.EnvironmentName.Equals("QA", StringComparison.OrdinalIgnoreCase))
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/Public-API/swagger.json", "Public API");
        c.SwaggerEndpoint("/swagger/Admin-API/swagger.json", "Admin API");
    });
}

app.UseForwardedHeaders();
app.UseHttpsRedirection();
app.UseRouting();

// Minimal security headers.
app.Use(async (context, next) =>
{
    var headers = context.Response.Headers;
    headers.Remove("Server");
    headers["X-Frame-Options"] = "DENY";
    headers["X-Content-Type-Options"] = "nosniff";
    headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
    await next();
});

app.UseCors(CorsPolicy);
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHealthChecks("/health");

app.Run();
