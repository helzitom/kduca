using Kduca.Application.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Kduca.Application;

/// <summary>Registro de los servicios de la capa de aplicación.</summary>
public static class DependencyInjection
{
    /// <summary>Registra los casos de uso y el reloj del sistema.</summary>
    /// <param name="services">Colección de servicios de la app.</param>
    /// <returns>La misma colección, para encadenar llamadas.</returns>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Reloj del sistema, reemplazable en pruebas
        services.TryAddSingleton(TimeProvider.System);

        services.AddScoped<ItemService>();
        services.AddScoped<SpaceService>();

        return services;
    }
}