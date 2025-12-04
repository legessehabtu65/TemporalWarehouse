using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using TemporalWarehouse.Application.Common.Behaviors;
using TemporalWarehouse.Application.Products.Commands;

namespace TemporalWarehouse.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Register MediatR
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssemblyContaining<CreateProductCommand>());

        // Register FluentValidation validators
        services.AddValidatorsFromAssemblyContaining<CreateProductCommand>();

        // Register MediatR pipeline behaviors
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(RequestLoggingBehavior<,>));

        return services;
    }
}

