using Kduca.Api.Mapping;
using Kduca.Application.Services;
using Kduca.Contracts.Requests;

namespace Kduca.Api.Endpoints;

/// <summary>Rutas HTTP de los elementos.</summary>
public static class ItemEndpoints
{
    /// <summary>Registra las rutas de elementos dentro del grupo indicado.</summary>
    /// <param name="api">Grupo base /api.</param>
    /// <returns>El mismo grupo, para encadenar llamadas.</returns>
    public static RouteGroupBuilder MapItemEndpoints(this RouteGroupBuilder api)
    {
        // Rutas que dependen del espacio
        var spaceItems = api.MapGroup("/spaces/{spaceId:guid}/items").WithTags("Items");
        spaceItems.MapGet("", ListItems);
        spaceItems.MapPost("", AddItem);

        // Rutas que actúan sobre un elemento concreto
        var items = api.MapGroup("/items").WithTags("Items");
        items.MapPut("/{id:guid}/renew", RenewItem);
        items.MapDelete("/{id:guid}", DeleteItem);

        return api;
    }

    /// <summary>Lista los elementos de un espacio con el orden indicado.</summary>
    /// <param name="spaceId">Espacio a consultar.</param>
    /// <param name="sort">Criterio de orden: name, soonest o latest.</param>
    /// <param name="service">Caso de uso de elementos.</param>
    /// <param name="ct">Token de cancelación.</param>
    private static async Task<IResult> ListItems(Guid spaceId, string? sort, ItemService service, CancellationToken ct)
    {
        var list = await service.GetItemsAsync(spaceId, ItemMapping.ToSort(sort), ct);
        return Results.Ok(list.Select(summary => summary.ToResponse()));
    }

    /// <summary>Añade un elemento al espacio.</summary>
    /// <param name="spaceId">Espacio al que se añade.</param>
    /// <param name="request">Datos del elemento.</param>
    /// <param name="service">Caso de uso de elementos.</param>
    /// <param name="ct">Token de cancelación.</param>
    private static async Task<IResult> AddItem(Guid spaceId, CreateItemRequest request, ItemService service, CancellationToken ct)
    {
        var summary = await service.AddItemAsync(
            spaceId,
            request.Name,
            request.Category.ToDomain(),
            request.ExpiresOn,
            request.NotifyDaysBefore,
            ct);

        return Results.Created($"/api/items/{summary.Item.Id}", summary.ToResponse());
    }

    /// <summary>Reinicia la fecha de vencimiento de un elemento.</summary>
    /// <param name="id">Elemento a renovar.</param>
    /// <param name="request">Nueva fecha de vencimiento.</param>
    /// <param name="service">Caso de uso de elementos.</param>
    /// <param name="ct">Token de cancelación.</param>
    private static async Task<IResult> RenewItem(Guid id, RenewItemRequest request, ItemService service, CancellationToken ct) =>
        await service.RenewItemAsync(id, request.NewExpiresOn, ct) ? Results.NoContent() : Results.NotFound();

    /// <summary>Elimina un elemento.</summary>
    /// <param name="id">Elemento a eliminar.</param>
    /// <param name="service">Caso de uso de elementos.</param>
    /// <param name="ct">Token de cancelación.</param>
    private static async Task<IResult> DeleteItem(Guid id, ItemService service, CancellationToken ct) =>
        await service.DeleteItemAsync(id, ct) ? Results.NoContent() : Results.NotFound();
}