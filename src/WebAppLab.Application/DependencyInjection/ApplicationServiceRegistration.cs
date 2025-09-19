using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using WebAppLab.Application.Mappers;
using WebAppLab.Application.Mediators;


namespace WebAppLab.Application.DependencyInjection;

public static class ApplicationServiceRegistration
{
    public static IServiceCollection RegisterApplicationServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IObjectMapper, ObjectMapper>();
        services.AddTransient<IMediator, Mediator>();
        services.AddHandlers(Assembly.GetExecutingAssembly());

        return services;
    }

    private static IServiceCollection AddHandlers(this IServiceCollection services, params Assembly[] assemblies)
    {
        // Find all types that implement IRequestHandler<,>
        var handlerTypes = assemblies.SelectMany(a => a.GetExportedTypes())
            .Where(t => t.GetInterfaces().Any(i =>
                i.IsGenericType &&
                i.GetGenericTypeDefinition() == typeof(IRequestHandler<,>) &&
                !t.IsAbstract && !t.IsInterface)) // Ensure it's a concrete, non-abstract class
            .ToList();

        foreach (var handlerType in handlerTypes)
        {
            // Get the specific IRequestHandler<TRequest, TResponse> interface implemented by this handler
            var implementedInterface = handlerType.GetInterfaces()
                .First(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IRequestHandler<,>));

            // Register the handler. Example: AddTransient(IRequestHandler<CreateProductCommand, Unit>, CreateProductCommandHandler)
            services.AddTransient(implementedInterface, handlerType);
        }

        return services;
    }
}
