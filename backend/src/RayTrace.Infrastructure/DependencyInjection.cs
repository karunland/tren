using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using RayTrace.Application.Interfaces;
using RayTrace.Infrastructure.Persistence;
using RayTrace.Infrastructure.Services;

namespace RayTrace.Infrastructure;

public static class InfraDependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContextFactory<AppDbContext>(opt => opt.UseNpgsql(connectionString));

        services.AddSingleton<TelemetryQueue>();
        services.AddSingleton<ITelemetryQueue>(sp => sp.GetRequiredService<TelemetryQueue>());

        return services;
    }
}
