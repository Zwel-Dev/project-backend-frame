using Microsoft.Extensions.Logging;
using EpicWorld.Application.Common.Interfaces;
using EpicWorld.Domain.Models;

namespace EpicWorld.Infrastructure.Services;

/// <summary>
/// Skeleton error logger — writes to the app log and returns a traceable
/// <see cref="ServiceActionResult"/>. Phase 6 can persist to an error table.
/// </summary>
public class AppErrorLogger : IAppErrorLogger
{
    private readonly ILogger<AppErrorLogger> _logger;

    public AppErrorLogger(ILogger<AppErrorLogger> logger)
    {
        _logger = logger;
    }

    public ServiceActionResult Log(string logLabel, string message, Exception ex, string requestor)
    {
        _logger.LogError(ex, "{Label}: {Message} (requestor={Requestor})", logLabel, message, requestor);
        return new ServiceActionResult
        {
            StatusTerm = "Error",
            Message = string.IsNullOrEmpty(message) ? ex.Message : message,
        };
    }
}
