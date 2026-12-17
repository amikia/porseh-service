using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using SharedKernel.Mediator.Abstractions;
using SharedKernel.Mediator.Core;
using System.Reflection;

namespace SharedKernel.Mediator.DiRegisters;

public static class MediatorServiceRegisters
{
    public static IServiceCollection AddMediator(this IServiceCollection services, params Assembly[] handlerAssemblies)
    {
        services.TryAddScoped<ISender, Sender>();

        foreach (var assembly in handlerAssemblies)
        {
            foreach (var type in assembly.GetTypes())
            {
                if (type.IsAbstract || type.IsInterface) continue;

                foreach (var iface in type.GetInterfaces())
                {
                    if (!iface.IsGenericType) continue;

                    var def = iface.GetGenericTypeDefinition();

                    if (def == typeof(IRequestHandler<,>) || def == typeof(IRequestHandler<>))
                    {
                        services.AddScoped(iface, type);
                    }
                }
            }
        }

        return services;
    }
}