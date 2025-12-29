using CleanArch.Template.Application.Services.Common;
using CleanArch.Template.Application.Services.Todos;
using CleanArch.Template.Application.Validation.Todo;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using CleanArch.Template.Application.Abstractions.Providers;

namespace CleanArch.Template.Application.Configuration;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ITodoService, TodoService>();
        services.AddSingleton<ITimeProvider, SystemTimeProvider>();
        services.AddSingleton<IIdGenerator, GuidIdGenerator>();
        services.AddValidatorsFromAssemblyContaining<TodoRequestValidator>(
            ServiceLifetime.Scoped,
            includeInternalTypes: true);

        return services;
    }
}
