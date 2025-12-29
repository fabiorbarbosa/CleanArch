using CleanArch.Template.Application.Abstractions.Repositories;
using CleanArch.Template.Infrastructure.Todos;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using StackExchange.Redis;

namespace CleanArch.Template.Infrastructure.Configurations;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var redisConnectionString = configuration.GetValue<string>("Redis:ConnectionString") ?? "localhost:6379";
        var redisOptions = ConfigurationOptions.Parse(redisConnectionString);
        redisOptions.AbortOnConnectFail = false;
        redisOptions.ConnectRetry = configuration.GetValue("Redis:ConnectRetry", 5);
        redisOptions.ConnectTimeout = configuration.GetValue("Redis:ConnectTimeout", 5000);
        redisOptions.SyncTimeout = configuration.GetValue("Redis:SyncTimeout", 3000);
        redisOptions.KeepAlive = configuration.GetValue("Redis:KeepAlive", 180);

        services.AddSingleton<IConnectionMultiplexer>(_ => ConnectionMultiplexer.Connect(redisOptions));
        services.AddHealthChecks()
            .AddRedis(redisConnectionString, name: "redis", failureStatus: HealthStatus.Unhealthy);

        services.AddScoped<ITodoRepository, TodoRepository>();
        return services;
    }
}
