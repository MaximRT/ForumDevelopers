using Application.Database;
using Application.Questions;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection serviceCollection)
    {
        serviceCollection.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);
        serviceCollection.AddScoped<IQuestionsService, QuestionsService>();

        return serviceCollection;
    }
}