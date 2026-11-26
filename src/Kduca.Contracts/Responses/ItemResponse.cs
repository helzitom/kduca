using Kduca.Contracts.Enums;

namespace Kduca.Contracts.Responses;

/// <summary>Elemento devuelto por la API, con los días ya calculados.</summary>
/// <param name="Id">Identificador del elemento.</param>
/// <param name="Name">Nombre del elemento.</param>
/// <param name="Category">Categoría.</param>
/// <param name="ExpiresOn">Fecha de vencimiento.</param>
/// <param name="DaysRemaining">Días restantes. Negativo = días desde que venció.</param>
/// <param name="IsExpired">True si ya venció.</param>
/// <param name="NotifyDaysBefore">Días de antelación para avisar.</param>
public record ItemResponse(
    Guid Id,
    string Name,
    ItemCategoryDto Category,
    DateOnly ExpiresOn,
    int DaysRemaining,
    bool IsExpired,
    int NotifyDaysBefore);