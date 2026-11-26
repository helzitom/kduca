using Kduca.Core.Domain.Entities;

namespace Kduca.Application.Ports.Output;

/// <summary>Puerto de persistencia para elementos.</summary>
public interface IItemRepository
{
    /// <summary>Obtiene todos los elementos de un espacio.</summary>
    /// <param name="spaceId">Identificador del espacio.</param>
    /// <param name="ct">Token de cancelación.</param>
    Task<IReadOnlyList<Item>> GetBySpaceAsync(Guid spaceId, CancellationToken ct);

    /// <summary>Obtiene un elemento por su identificador.</summary>
    /// <param name="id">Identificador del elemento.</param>
    /// <param name="ct">Token de cancelación.</param>
    /// <returns>El elemento, o null si no existe.</returns>
    Task<Item?> GetByIdAsync(Guid id, CancellationToken ct);

    /// <summary>Registra un elemento nuevo.</summary>
    /// <param name="item">Elemento a registrar.</param>
    /// <param name="ct">Token de cancelación.</param>
    Task AddAsync(Item item, CancellationToken ct);

    /// <summary>Marca un elemento para su eliminación.</summary>
    /// <param name="item">Elemento a eliminar.</param>
    void Remove(Item item);
}