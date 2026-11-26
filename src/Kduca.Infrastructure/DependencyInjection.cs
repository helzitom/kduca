using Kduca.Application.Ports.Output;
using Kduca.Infrastructure.Persistence;
using Kduca.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Kduca.Infrastructure;

/// <summary>Registro de los adaptadores de infraestructura.</summary>
public static class DependencyInjection
{
    /// <summary>Registra PostgreSQL y los repositorios que implementan los puertos.</summary>
    /// <param name="services">Colección de servicios de la app.</param>
    /// <param name="configuration">Configuración con la cadena de conexión.</param>
    /// <returns>La misma colección, para encadenar llamadas.</returns>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // DATABASE_URL en Render; appsettings.Development.json en local
        var connectionString = Environment.GetEnvironmentVariable("DATABASE_URL")
                               ?? configuration.GetConnectionString("Default");

        services.AddDbContext<KducaDbContext>(o => o.UseNpgsql(connectionString));

        services.AddScoped<IItemRepository, ItemRepository>();
        services.AddScoped<ISpaceRepository, SpaceRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }

    /// <summary>Aplica las migraciones pendientes al arrancar la aplicación.</summary>
    /// <param name="services">Proveedor de servicios ya construido.</param>
    public static void ApplyMigrations(this IServiceProvider services)
    {
        // Crea un ámbito temporal solo para la migración
        using var scope = services.CreateScope();
        scope.ServiceProvider.GetRequiredService<KducaDbContext>().Database.Migrate();
    }
}