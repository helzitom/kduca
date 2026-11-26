using Kduca.Core.Domain.Entities;

namespace Kduca.Application.Models;

/// <summary>Elemento con su estado calculado respecto a hoy.</summary>
/// <param name="Item">Elemento del dominio.</param>
/// <param name="DaysRemaining">Días restantes. Negativo = días desde que venció.</param>
/// <param name="IsExpired">True si ya venció.</param>
public record ItemSummary(Item Item, int DaysRemaining, bool IsExpired);