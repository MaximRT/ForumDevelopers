using Application.Questions;
using FluentValidation;
using Infrastructure.PostgreSQL.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.PostgreSQL;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructurePostgreSql(this IServiceCollection serviceCollection)
    {

        serviceCollection.AddScoped<IQuestionsRepository, QuestionsEfCoreRepository>();
        serviceCollection.AddDbContext<QuestionsDbContext>();

        return serviceCollection;
    }
}