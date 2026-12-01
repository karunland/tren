using System.Text.Json;
using MediatR;
using RayTrace.Api.Data;
using RayTrace.Api.Helper;
using RayTrace.Api.Hubs;
using RayTrace.Api.Workers;
using RayTrace.Application;
using RayTrace.Application.Features.Train;
using RayTrace.Infrastructure;
using RayTrace.Infrastructure.Persistence;

namespace RayTrace.Api.Extensions;

public static class ServiceExtensions
{
    public static IServiceCollection AddApiServices(this IServiceCollection services, IConfiguration config)
    {
        services.AddControllers();
        services.AddSignalR();
        services.AddApplication();

        // lets allow anyone for now
        services.AddCors(options =>
        {
            options.AddDefaultPolicy(policy =>
            {
                policy.SetIsOriginAllowed(_ => true)
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowCredentials();
            });
        });

        // load infos of marmaray for frontend and backend
        var jsonPath = Path.Combine(AppContext.BaseDirectory, "Data", "marmaray.json");
        var marmarayInfos = JsonSerializer.Deserialize<MarmarayInfos>(
            File.ReadAllText(jsonPath),
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
            ?? throw new InvalidOperationException("marmaray.json yüklenemedi.");

        services.AddSingleton(marmarayInfos);
        services.AddSingleton(RailLine.FromMarmarayInfos(marmarayInfos));
        services.AddSingleton<ConsoleUi>();

        var connectionString = config.GetConnectionString("Default")
            ?? throw new InvalidOperationException("ConnectionStrings:Default tanımlı değil.");
        services.AddInfrastructure(connectionString);
        services.AddHostedService<TelemetryBatchWriterWorker>();

        return services;
    }

    // basic informations for frontend and signalr
    public static WebApplication MapApiEndpoints(this WebApplication app)
    {
        app.MapGet("/api/marmaray", (MarmarayInfos marmaray) => Results.Ok(marmaray))
            .RequireAuthorization();

        app.MapGet("/api/train", async (ISender sender) =>
        {
            var status = await sender.Send(new GetTrainStatusQuery());
            return status is null ? Results.NotFound() : Results.Ok(status);
        })
        .RequireAuthorization();

        app.MapControllers();

        app.MapHub<GpsHub>("/gps-telemetry");
        app.MapHub<TelemetryHub>("/feature-telemetry");
        app.MapHub<DashboardHub>("/hubs/dashboard");

        return app;
    }

    public static async Task MigrateAndSeedAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<RayTraceDbContext>();
        await AuthSeeder.SeedAsync(db);
    }
}
