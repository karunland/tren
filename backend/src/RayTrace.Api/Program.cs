using System.Text.Json;
using RayTrace.Api.Data;
using RayTrace.Api.Helper;
using RayTrace.Api.Hubs;
using RayTrace.Api.Workers;
using RayTrace.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddSignalR();

var jsonPath = Path.Combine(AppContext.BaseDirectory, "Data", "marmaray.json");

var marmarayInfos = JsonSerializer.Deserialize<MarmarayInfos>(
    File.ReadAllText(jsonPath),
    new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
    ?? throw new InvalidOperationException("marmaray.json yüklenemedi.");

builder.Services.AddSingleton(marmarayInfos);
builder.Services.AddSingleton(RailLine.FromMarmarayInfos(marmarayInfos));
builder.Services.AddSingleton<ConsoleUi>();

var connectionString = builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException("ConnectionStrings:Default tanımlı değil.");
builder.Services.AddInfrastructure(connectionString);
builder.Services.AddHostedService<TelemetryBatchWriterWorker>();

var app = builder.Build();

app.MapOpenApi();

app.MapHub<GpsTelemetryHub>("/gps-telemetry");
app.MapHub<FeatureTelemetryHub>("/feature-telemetry");
app.MapHub<DashboardHub>("/hubs/dashboard");

app.Run();
