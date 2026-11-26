using Kduca.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kduca.Infrastructure.Persistence.Configurations;

/// <summary>Mapeo de la entidad Item a la tabla de PostgreSQL.</summary>
public class ItemConfiguration : IEntityTypeConfiguration<Item>
{
    /// <summary>Define claves, longitudes, tipos e índices de Item.</summary>
    /// <param name="builder">Constructor de la configuración.</param>
    public void Configure(EntityTypeBuilder<Item> builder)
    {
        builder.HasKey(i => i.Id);
        builder.Property(i => i.Name).HasMaxLength(200);

        // Fecha pura en PostgreSQL, sin hora
        builder.Property(i => i.ExpiresOn).HasColumnType("date");

        // Índice para ordenar por vencimiento dentro de un espacio
        builder.HasIndex(i => new { i.SpaceId, i.ExpiresOn });
    }
}