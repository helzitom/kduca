using Kduca.Application.Ports.Output;
using Kduca.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Kduca.Infrastructure.Persistence.Repositories;

/// <summary>Adaptador del puerto IItemRepository usando EF Core.</summary>
/// <param name="db">Contexto de base de datos.</param>
public class ItemRepository(KducaDbContext db) : IItemRepository
{
    /// <summary>Devuelve los elementos de un espacio.</summary>
    /// <param name="spaceId">Identificador del espacio.</param>
    /// <param name="ct">Token de cancelación.</param>
    public async Task<IReadOnlyList<Item>> GetBySpaceAsync(Guid spaceId, CancellationToken ct) =>
        await db.Items.Where(i => i.SpaceId == spaceId).ToListAsync(ct);

    /// <summary>Busca un elemento por su identificador.</summary>
    /// <param name="id">Identificador del elemento.</param>
    /// <param name="ct">Token de cancelación.</param>
    public Task<Item?> GetByIdAsync(Guid id, CancellationToken ct) =>
        db.Items.FirstOrDefaultAsync(i => i.Id == id, ct);

    /// <summary>Registra un elemento nuevo en el contexto.</summary>
    /// <param name="item">Elemento a registrar.</param>
    /// <param name="ct">Token de cancelación.</param>
    public async Task AddAsync(Item item, CancellationToken ct) =>
        await db.Items.AddAsync(item, ct);

    /// <summary>Marca un elemento para eliminarlo en el próximo guardado.</summary>
    /// <param name="item">Elemento a eliminar.</param>
    public void Remove(Item item) => db.Items.Remove(item);
}