using Application;
using Application.Questions;
using FluentValidation;
using Infrastructure.PostgreSQL;

namespace Web;

public static class DependencyInjection
{
    public static IServiceCollection AddProgramDependencies(this IServiceCollection serviceCollection)
    {
        return serviceCollection
            .AddWebDependencies()
            .AddApplication()
            .AddInfrastructurePostgreSql();
    }

    private static IServiceCollection AddWebDependencies(this IServiceCollection serviceCollection)
    {
        serviceCollection.AddControllers();
        serviceCollection.AddOpenApi();

        return serviceCollection;
    }
}