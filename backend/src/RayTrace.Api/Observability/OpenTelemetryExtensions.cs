using System.Reflection;
using OpenTelemetry.Logs;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Serilog;
using Serilog.Sinks.OpenTelemetry;

namespace RayTrace.Api.Observability;

public static class OpenTelemetryExtensions
{
    public static IServiceCollection AddAppObservability(
        this IServiceCollection services,
        IConfiguration configuration,
        IWebHostEnvironment environment,
        string applicationName)
    {
        var otlpEndpoint = configuration["OpenTelemetry:OtlpEndpoint"] ?? "http://localhost:4317";

        services.AddSingleton<Instrumentor>();

        // 1. Serilog ile OTLP log export
        Log.Logger = new LoggerConfiguration()
            .WriteTo.OpenTelemetry(options =>
            {
                options.Endpoint = otlpEndpoint;
                options.Protocol = OtlpProtocol.Grpc;
                options.ResourceAttributes = new Dictionary<string, object>
                {
                    ["service.name"] = applicationName,
                    ["service_name"] = applicationName,
                    ["environment.name"] = environment.EnvironmentName
                };
            })
            .WriteTo.Console(new Serilog.Formatting.Json.JsonFormatter())
            .CreateLogger();

        services.AddLogging(logging =>
        {
            logging.AddOpenTelemetry(otlpOptions =>
            {
                otlpOptions.IncludeFormattedMessage = true;
                otlpOptions.IncludeScopes = true;
                otlpOptions.AddOtlpExporter(exporterOptions =>
                {
                    exporterOptions.Endpoint = new Uri(otlpEndpoint);
                    exporterOptions.Protocol = OpenTelemetry.Exporter.OtlpExportProtocol.Grpc;
                });
            });
        });

        void ConfigureResource(ResourceBuilder resource)
        {
            var assembly = Assembly.GetExecutingAssembly().GetName();
            var assemblyVersion = assembly.Version?.ToString() ?? "1.0.0";
            resource.AddService(applicationName, serviceVersion: assemblyVersion)
                .AddTelemetrySdk()
                .AddAttributes(new Dictionary<string, object>
                {
                    ["environment.name"] = environment.EnvironmentName,
                    ["app.group"] = "main"
                });
        }

        services.AddOpenTelemetry()
            .ConfigureResource(ConfigureResource)
            .WithTracing(tracerProviderBuilder =>
                tracerProviderBuilder
                    .AddSource(Instrumentor.ServiceName)
                    .AddAspNetCoreInstrumentation(opts =>
                    {
                        opts.Filter = context =>
                        {
                            var ignore = new[] { "/swagger", "/metrics", "/hangfire" };
                            return !ignore.Any(s => context.Request.Path.ToString().Contains(s, StringComparison.OrdinalIgnoreCase));
                        };
                        opts.RecordException = true;
                    })
                    .AddHttpClientInstrumentation()
                    .AddOtlpExporter(otlpOptions =>
                    {
                        otlpOptions.Endpoint = new Uri(otlpEndpoint);
                        otlpOptions.Protocol = OpenTelemetry.Exporter.OtlpExportProtocol.Grpc;
                    }))
            .WithMetrics(metricsProviderBuilder =>
                metricsProviderBuilder
                    .AddMeter(Instrumentor.ServiceName)
                    .AddRuntimeInstrumentation()
                    .AddAspNetCoreInstrumentation()
                    .AddHttpClientInstrumentation()
                    .AddOtlpExporter(otlpOptions =>
                    {
                        otlpOptions.Endpoint = new Uri(otlpEndpoint);
                        otlpOptions.Protocol = OpenTelemetry.Exporter.OtlpExportProtocol.Grpc;
                    }));

        return services;
    }
}
