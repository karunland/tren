using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using RayTrace.Application.Interfaces;
using RayTrace.Infrastructure.Persistence;
using RayTrace.Infrastructure.Repositories;
using RayTrace.Infrastructure.Services;

namespace RayTrace.Infrastructure;

public static class InfraDependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<RayTraceDbContext>(opt => opt.UseNpgsql(connectionString));

        services.AddSingleton<TelemetryQueue>();
        services.AddSingleton<ITelemetryQueue>(sp => sp.GetRequiredService<TelemetryQueue>());
        services.AddSingleton<ITrainStateStore, InMemoryTrainStateStore>();
        services.AddScoped<ITelemetryReadRepository, TelemetryReadRepository>();
        services.AddScoped<IDefectReadRepository, InMemoryDefectReadRepository>();

        return services;
    }
}
