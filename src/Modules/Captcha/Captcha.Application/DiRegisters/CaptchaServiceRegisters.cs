using Captcha.Application.Options;
using Captcha.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Captcha.Application.DiRegisters;

public static class CaptchaServiceRegisters
{
    public static IServiceCollection RegisterCaptchaServices(this IServiceCollection services)
    {
        services.AddSingleton<CaptchaOptions>();
        services.AddScoped<ICaptchaService, CaptchaService>();

        return services;
    }
}