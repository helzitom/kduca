using Kduca.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kduca.Infrastructure.Persistence.Configurations;

/// <summary>Mapeo de la entidad Space a la tabla de PostgreSQL.</summary>
public class SpaceConfiguration : IEntityTypeConfiguration<Space>
{
    /// <summary>Define claves, longitudes e índices de Space.</summary>
    /// <param name="builder">Constructor de la configuración.</param>
    public void Configure(EntityTypeBuilder<Space> builder)
    {
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Name).HasMaxLength(100);

        // Cada código de invitación debe ser único
        builder.HasIndex(s => s.ShareCode).IsUnique();
    }
}