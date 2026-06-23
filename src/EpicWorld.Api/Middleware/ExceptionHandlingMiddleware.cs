using System.Text.Json;
using EpicWorld.Application.Common.Exceptions;
using FluentValidation;

namespace EpicWorld.Api.Middleware;

/// <summary>
/// Catches unhandled exceptions and returns the standard response envelope
/// (`{ success:false, message, data:null, errors? }`) with a sensible status:
/// validation → 400, not-found → 404, forbidden → 403, unauth → 401, else 500.
/// Keeps every error response shaped like the success responses.
/// </summary>
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;
    private readonly IHostEnvironment _env;
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger,
        IHostEnvironment env)
    {
        _next = next;
        _logger = logger;
        _env = env;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleAsync(context, ex);
        }
    }

    private async Task HandleAsync(HttpContext context, Exception ex)
    {
        var (status, message, errors) = Map(ex);
        if (status >= StatusCodes.Status500InternalServerError)
        {
            _logger.LogError(ex, "Unhandled exception ({Path})", context.Request.Path);
        }

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = status;

        var body = new
        {
            success = false,
            message,
            data = (object?)null,
            errors,
        };
        await context.Response.WriteAsync(JsonSerializer.Serialize(body, Json));
    }

    private (int Status, string Message, object? Errors) Map(Exception ex) => ex switch
    {
        ValidationException v => (
            StatusCodes.Status400BadRequest,
            "One or more validation errors occurred.",
            v.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(g => ToCamel(g.Key), g => g.Select(e => e.ErrorMessage).ToArray())),
        AppRuleException r => (StatusCodes.Status400BadRequest, r.Message, (object?)null),
        NotFoundException n => (StatusCodes.Status404NotFound, n.Message, (object?)null),
        ForbiddenAccessException f => (StatusCodes.Status403Forbidden, f.Message, (object?)null),
        UnauthorizedAccessException => (StatusCodes.Status401Unauthorized, "Authentication required.", (object?)null),
        _ => (
            StatusCodes.Status500InternalServerError,
            _env.IsDevelopment() ? ex.Message : "An unexpected error occurred.",
            (object?)null),
    };

    private static string ToCamel(string s) =>
        string.IsNullOrEmpty(s) ? s : char.ToLowerInvariant(s[0]) + s[1..];
}
