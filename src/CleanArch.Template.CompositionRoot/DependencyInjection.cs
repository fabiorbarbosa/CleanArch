using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using AppDI = CleanArch.Template.Application.Configuration.DependencyInjection;
using InfraDI = CleanArch.Template.Infrastructure.Configurations.DependencyInjection;

namespace CleanArch.Template.CompositionRoot;

public static class DependencyInjection
{
    public static IServiceCollection AddCompositionRoot(this IServiceCollection services,
        IConfiguration configuration)
    {
        AppDI.AddApplication(services);
        InfraDI.AddInfrastructure(services, configuration);

        return services;
    }
}
