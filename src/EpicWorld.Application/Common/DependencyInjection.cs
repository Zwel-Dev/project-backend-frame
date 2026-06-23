using EpicWorld.Application.Common.Behaviours;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace EpicWorld.Application.Common;

/// <summary>
/// Application composition root: MediatR (CQRS handlers) + the cross-cutting
/// pipeline behaviours + FluentValidation discovery. Feature handlers and
/// validators register automatically as they're added under <c>Features/</c>.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = typeof(AssemblyMarker).Assembly;

        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(assembly);
            // Order = outer → inner: log everything, validate before work,
            // then open a transaction only for the actual handler.
            cfg.AddOpenBehavior(typeof(LoggingBehaviour<,>));
            cfg.AddOpenBehavior(typeof(ValidationBehaviour<,>));
            cfg.AddOpenBehavior(typeof(TransactionBehaviour<,>));
        });
        services.AddValidatorsFromAssembly(assembly);

        return services;
    }
}
