using Kduca.Application.Models;
using Kduca.Application.Ports.Output;
using Kduca.Core.Domain.Entities;
using Kduca.Core.Domain.Enums;

namespace Kduca.Application.Services;

/// <summary>Casos de uso de los elementos: listar, añadir, renovar y eliminar.</summary>
/// <param name="items">Puerto de persistencia de elementos.</param>
/// <param name="unitOfWork">Puerto que confirma los cambios.</param>
/// <param name="clock">Reloj inyectable para calcular "hoy".</param>
public class ItemService(IItemRepository items, IUnitOfWork unitOfWork, TimeProvider clock)
{
    /// <summary>Lista los elementos de un espacio con su estado calculado.</summary>
    /// <param name="spaceId">Espacio a consultar.</param>
    /// <param name="sort">Criterio de orden.</param>
    /// <param name="ct">Token de cancelación.</param>
    /// <returns>Elementos ordenados con sus días restantes.</returns>
    public async Task<IReadOnlyList<ItemSummary>> GetItemsAsync(Guid spaceId, ItemSort sort, CancellationToken ct)
    {
        // Fecha de referencia para todos los cálculos de esta consulta
        var today = Today();

        var list = await items.GetBySpaceAsync(spaceId, ct);

        return ApplySort(list, sort)
            .Select(item => Summarize(item, today))
            .ToList();
    }

    /// <summary>Crea un elemento nuevo dentro de un espacio.</summary>
    /// <param name="spaceId">Espacio al que se añade.</param>
    /// <param name="name">Nombre del elemento.</param>
    /// <param name="category">Categoría.</param>
    /// <param name="expiresOn">Fecha de vencimiento.</param>
    /// <param name="notifyDaysBefore">Días de antelación para avisar.</param>
    /// <param name="ct">Token de cancelación.</param>
    /// <returns>El elemento creado con su estado calculado.</returns>
    public async Task<ItemSummary> AddItemAsync(Guid spaceId, string name, ItemCategory category,
        DateOnly expiresOn, int notifyDaysBefore, CancellationToken ct)
    {
        // La entidad valida nombre y antelación
        var item = new Item(spaceId, name, category, expiresOn, notifyDaysBefore);

        await items.AddAsync(item, ct);
        await unitOfWork.SaveChangesAsync(ct);

        return Summarize(item, Today());
    }

    /// <summary>Reinicia la fecha de vencimiento de un elemento.</summary>
    /// <param name="itemId">Elemento a renovar.</param>
    /// <param name="newExpiresOn">Nueva fecha de vencimiento.</param>
    /// <param name="ct">Token de cancelación.</param>
    /// <returns>True si se actualizó; false si el elemento no existe.</returns>
    public async Task<bool> RenewItemAsync(Guid itemId, DateOnly newExpiresOn, CancellationToken ct)
    {
        var item = await items.GetByIdAsync(itemId, ct);
        if (item is null) return false;

        item.Renew(newExpiresOn);
        await unitOfWork.SaveChangesAsync(ct);
        return true;
    }

    /// <summary>Elimina un elemento.</summary>
    /// <param name="itemId">Elemento a eliminar.</param>
    /// <param name="ct">Token de cancelación.</param>
    /// <returns>True si se eliminó; false si el elemento no existe.</returns>
    public async Task<bool> DeleteItemAsync(Guid itemId, CancellationToken ct)
    {
        var item = await items.GetByIdAsync(itemId, ct);
        if (item is null) return false;

        items.Remove(item);
        await unitOfWork.SaveChangesAsync(ct);
        return true;
    }

    /// <summary>Obtiene la fecha actual usando el reloj inyectado.</summary>
    /// <returns>Fecha de hoy, sin hora.</returns>
    private DateOnly Today() => DateOnly.FromDateTime(clock.GetLocalNow().DateTime);

    /// <summary>Añade el estado calculado a un elemento.</summary>
    /// <param name="item">Elemento a resumir.</param>
    /// <param name="today">Fecha de referencia.</param>
    /// <returns>Resumen con días restantes y estado de vencimiento.</returns>
    private static ItemSummary Summarize(Item item, DateOnly today) =>
        new(item, item.DaysRemaining(today), item.IsExpired(today));

    /// <summary>Ordena la secuencia según el criterio elegido.</summary>
    /// <param name="list">Elementos a ordenar.</param>
    /// <param name="sort">Criterio de orden.</param>
    /// <returns>Secuencia ordenada.</returns>
    private static IEnumerable<Item> ApplySort(IEnumerable<Item> list, ItemSort sort) => sort switch
    {
        ItemSort.ExpiresSoonest => list.OrderBy(i => i.ExpiresOn),
        ItemSort.ExpiresLatest => list.OrderByDescending(i => i.ExpiresOn),
        _ => list.OrderBy(i => i.Name)
    };
}