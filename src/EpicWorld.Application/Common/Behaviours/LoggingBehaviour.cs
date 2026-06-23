using System.Diagnostics;
using MediatR;
using Microsoft.Extensions.Logging;

namespace EpicWorld.Application.Common.Behaviours;

/// <summary>Outermost behaviour: logs each request name and how long it took.</summary>
public class LoggingBehaviour<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly ILogger<LoggingBehaviour<TRequest, TResponse>> _logger;

    public LoggingBehaviour(ILogger<LoggingBehaviour<TRequest, TResponse>> logger) => _logger = logger;

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var name = typeof(TRequest).Name;
        var sw = Stopwatch.StartNew();
        try
        {
            return await next();
        }
        finally
        {
            sw.Stop();
            _logger.LogInformation("{Request} handled in {Elapsed} ms", name, sw.ElapsedMilliseconds);
        }
    }
}
