using RayTrace.Api.Extensions;
using RayTrace.Api.Observability;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddAppObservability(builder.Configuration, builder.Environment, Instrumentor.ServiceName)
    .AddApiServices(builder.Configuration)
    .AddJwtAuth(builder.Configuration)
    .AddSwaggerWithAuth();

builder.Host.UseSerilog();

var app = builder.Build();

app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.UseSwaggerWithUi();
app.MapApiEndpoints();

try
{
    app.Run();
}
finally
{
    Log.CloseAndFlush();
}
