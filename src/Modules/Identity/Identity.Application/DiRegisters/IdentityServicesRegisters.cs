using Identity.DataAccess.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Identity.Application.DiRegisters;

public static class IdentityServicesRegisters
{
    public static IServiceCollection RegisterIdentityServices(this IServiceCollection services)
    {
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        services.AddScoped<IRoleRepository, RoleRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IUserRoleRepository, UserRoleRepository>();

        return services;
    }
}