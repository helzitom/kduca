using Kduca.Application.Ports.Output;

namespace Kduca.Infrastructure.Persistence;

/// <summary>Adaptador de IUnitOfWork que delega en el DbContext.</summary>
/// <param name="db">Contexto de base de datos.</param>
public class UnitOfWork(KducaDbContext db) : IUnitOfWork
{
    /// <summary>Persiste todos los cambios pendientes en PostgreSQL.</summary>
    /// <param name="ct">Token de cancelación.</param>
    public async Task SaveChangesAsync(CancellationToken ct) =>
        await db.SaveChangesAsync(ct);
}