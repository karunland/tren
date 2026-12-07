using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using RayTrace.Application.DTOs;
using RayTrace.Application.Validators;

namespace RayTrace.Application;

public static class AppDependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(typeof(AppDependencyInjection).Assembly));

        services.AddScoped<IValidator<LoginRequest>, LoginRequestValidator>();

        return services;
    }
}
