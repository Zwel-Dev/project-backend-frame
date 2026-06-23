using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace EpicWorld.Application.Common;

/// <summary>
/// Application composition root: MediatR (CQRS handlers) + FluentValidation
/// discovery across this assembly. Feature handlers/validators register
/// automatically as they're added under <c>Features/</c>.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = typeof(AssemblyMarker).Assembly;

        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(assembly));
        services.AddValidatorsFromAssembly(assembly);

        return services;
    }
}
