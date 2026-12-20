using Microsoft.Extensions.DependencyInjection;
using Survey.DataAccess.Repositories;
using Survey.DataAccess.UnitOfWork;

namespace Survey.Application.DiRegisters;

public static class SurveyServicesRegisters
{
    public static IServiceCollection RegisterSurveyServices(this IServiceCollection services)
    {
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IAnswerRepository, AnswerRepository>();
        services.AddScoped<IQuestionOptionRepository, QuestionOptionRepository>();
        services.AddScoped<IQuestionRepository, QuestionRepository>();
        services.AddScoped<IResponseRepository, ResponseRepository>();
        services.AddScoped<ISurveyFormRepository, SurveyFormRepository>();

        return services;
    }
}