using Kduca.Application.Models;
using Kduca.Contracts.Enums;
using Kduca.Contracts.Responses;
using Kduca.Core.Domain.Enums;

namespace Kduca.Api.Mapping;

/// <summary>Conversiones entre el dominio, la aplicación y los contratos de elementos.</summary>
public static class ItemMapping
{
    /// <summary>Convierte un resumen de elemento en la respuesta HTTP.</summary>
    /// <param name="summary">Elemento con su estado calculado.</param>
    /// <returns>Respuesta lista para serializar en JSON.</returns>
    public static ItemResponse ToResponse(this ItemSummary summary)
    {
        var item = summary.Item;
        return new ItemResponse(
            item.Id,
            item.Name,
            item.Category.ToDto(),
            item.ExpiresOn,
            summary.DaysRemaining,
            summary.IsExpired,
            item.NotifyDaysBefore);
    }

    /// <summary>Convierte la categoría del dominio en la del contrato.</summary>
    /// <param name="category">Categoría del dominio.</param>
    /// <returns>Categoría del contrato.</returns>
    public static ItemCategoryDto ToDto(this ItemCategory category) => category switch
    {
        ItemCategory.Producto => ItemCategoryDto.Producto,
        ItemCategory.Documento => ItemCategoryDto.Documento,
        ItemCategory.Recibo => ItemCategoryDto.Recibo,
        ItemCategory.Otro => ItemCategoryDto.Otro,
        _ => throw new ArgumentOutOfRangeException(nameof(category))
    };

    /// <summary>Convierte la categoría del contrato en la del dominio.</summary>
    /// <param name="category">Categoría recibida en la petición.</param>
    /// <returns>Categoría del dominio.</returns>
    public static ItemCategory ToDomain(this ItemCategoryDto category) => category switch
    {
        ItemCategoryDto.Producto => ItemCategory.Producto,
        ItemCategoryDto.Documento => ItemCategory.Documento,
        ItemCategoryDto.Recibo => ItemCategory.Recibo,
        ItemCategoryDto.Otro => ItemCategory.Otro,
        _ => throw new ArgumentOutOfRangeException(nameof(category))
    };

    /// <summary>Convierte el texto del parámetro ?sort= en el criterio de la aplicación.</summary>
    /// <param name="sort">Valor de la query string: name, soonest o latest.</param>
    /// <returns>Criterio de orden; por defecto, alfabético.</returns>
    public static ItemSort ToSort(string? sort) => sort switch
    {
        "soonest" => ItemSort.ExpiresSoonest,
        "latest" => ItemSort.ExpiresLatest,
        _ => ItemSort.Name
    };
}