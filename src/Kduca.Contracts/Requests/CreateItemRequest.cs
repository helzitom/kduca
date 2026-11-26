using Kduca.Contracts.Enums;

namespace Kduca.Contracts.Requests;

/// <summary>Petición para añadir un elemento a un espacio.</summary>
/// <param name="Name">Nombre del elemento.</param>
/// <param name="Category">Categoría del elemento.</param>
/// <param name="ExpiresOn">Fecha de vencimiento.</param>
/// <param name="NotifyDaysBefore">Días de antelación para avisar.</param>
public record CreateItemRequest(string Name, ItemCategoryDto Category, DateOnly ExpiresOn, int NotifyDaysBefore);