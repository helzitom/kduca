using Kduca.Application.Ports.Output;
using Kduca.Core.Domain.Entities;

namespace Kduca.Application.Tests.Fakes;

/// <summary>Repositorio en memoria que implementa el puerto IItemRepository para las pruebas.</summary>
public class FakeItemRepository : IItemRepository
{
    /// <summary>Elementos guardados en memoria.</summary>
    public List<Item> Items { get; } = new();

    /// <summary>Devuelve los elementos que pertenecen al espacio indicado.</summary>
    /// <param name="spaceId">Identificador del espacio.</param>
    /// <param name="ct">Token de cancelación.</param>
    public Task<IReadOnlyList<Item>> GetBySpaceAsync(Guid spaceId, CancellationToken ct) =>
        Task.FromResult<IReadOnlyList<Item>>(Items.Where(i => i.SpaceId == spaceId).ToList());

    /// <summary>Busca un elemento por su identificador.</summary>
    /// <param name="id">Identificador del elemento.</param>
    /// <param name="ct">Token de cancelación.</param>
    public Task<Item?> GetByIdAsync(Guid id, CancellationToken ct) =>
        Task.FromResult(Items.FirstOrDefault(i => i.Id == id));

    /// <summary>Añade un elemento a la lista en memoria.</summary>
    /// <param name="item">Elemento a añadir.</param>
    /// <param name="ct">Token de cancelación.</param>
    public Task AddAsync(Item item, CancellationToken ct)
    {
        Items.Add(item);
        return Task.CompletedTask;
    }

    /// <summary>Quita un elemento de la lista en memoria.</summary>
    /// <param name="item">Elemento a eliminar.</param>
    public void Remove(Item item) => Items.Remove(item);
}