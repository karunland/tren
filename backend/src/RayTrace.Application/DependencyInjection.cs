using Microsoft.Extensions.DependencyInjection;

namespace RayTrace.Application;

public static class AppDependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(typeof(AppDependencyInjection).Assembly));

        return services;
    }
}
