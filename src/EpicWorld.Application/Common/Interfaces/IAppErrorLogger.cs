using EpicWorld.Domain.Models;

namespace EpicWorld.Application.Common.Interfaces;

/// <summary>
/// Persists an error log entry and returns a ServiceActionResult that wraps the
/// stored log id so handlers can surface a traceable error to the client.
/// </summary>
public interface IAppErrorLogger
{
    ServiceActionResult Log(string logLabel, string message, Exception ex, string requestor);
}
