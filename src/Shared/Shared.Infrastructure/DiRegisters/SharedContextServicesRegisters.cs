using Microsoft.Extensions.DependencyInjection;
using Shared.Infrastructure.SharedContextServices;

namespace Shared.Infrastructure.DiRegisters;

public static class SharedContextServicesRegisters
{
    public static IServiceCollection RegisterSharedContextServices(this IServiceCollection services)
    {
        services.AddScoped<IUserService, UserService>();

        return services;
    }
}