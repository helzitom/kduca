using Kduca.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Kduca.Infrastructure.Persistence;

/// <summary>Contexto de EF Core. La configuración de cada entidad vive en su propio archivo.</summary>
/// <param name="options">Opciones de conexión.</param>
public class KducaDbContext(DbContextOptions<KducaDbContext> options) : DbContext(options)
{
    /// <summary>Tabla de espacios.</summary>
    public DbSet<Space> Spaces => Set<Space>();

    /// <summary>Tabla de elementos.</summary>
    public DbSet<Item> Items => Set<Item>();

    /// <summary>Aplica todas las configuraciones IEntityTypeConfiguration del ensamblado.</summary>
    /// <param name="modelBuilder">Constructor del modelo.</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(KducaDbContext).Assembly);
    }
}