using Kduca.Core.Domain.Enums;

namespace Kduca.Core.Domain.Entities;

/// <summary>Elemento con fecha de vencimiento dentro de un espacio.</summary>
public class Item
{
    /// <summary>ID único del elemento.</summary>
    public Guid Id { get; private set; } = Guid.NewGuid();

    /// <summary>Espacio al que pertenece</summary>
    public Guid SpaceId { get; private set; }

    /// <summary>Nombre visible del elemento</summary>
    public string Name { get; private set; } = string.Empty;

    /// <summary>Categoría del elemento </summary>
    public ItemCategory Category { get; private set; }

    /// <summary>Fecha de vencimiento, sin hora.</summary>
    public DateOnly ExpiresOn { get; private set; }

    /// <summary>Días de antelación para avisar antes del vencimiento.</summary>
    public int NotifyDaysBefore { get; private set; }

    /// <summary>Crea un elemento y valida sus reglas de negocio.</summary>
    /// <param name="spaceId">Espacio al que pertenece.</param>
    /// <param name="name">Nombre del elemento.</param>
    /// <param name="category">Categoría.</param>
    /// <param name="expiresOn">Fecha de vencimiento.</param>
    /// <param name="notifyDaysBefore">Días de antelación para avisar.</param>
    public Item(Guid spaceId, string name, ItemCategory category, DateOnly expiresOn, int notifyDaysBefore)
    {
        // Nombre  obligatorio
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("El nombre es obligatorio.", nameof(name));

        // Días de aviso no pueden ser negativos
        if (notifyDaysBefore < 0)
            throw new ArgumentOutOfRangeException(nameof(notifyDaysBefore), "No puede ser negativo.");

        SpaceId = spaceId;
        Name = name.Trim();
        Category = category;
        ExpiresOn = expiresOn;
        NotifyDaysBefore = notifyDaysBefore;
    }

    /// <summary>Constructor sin parámetros requerido por EF Core.</summary>
    private Item() { }

    /// <summary>Calcula los días restantes. Si es negativo, son los días desde que venció.</summary>
    /// <param name="today">Fecha de referencia.</param>
    /// <returns>Diferencia en días entre el vencimiento y la fecha de referencia.</returns>
    public int DaysRemaining(DateOnly today) => ExpiresOn.DayNumber - today.DayNumber;

    /// <summary>Indica si el elemento ya venció.</summary>
    /// <param name="today">Fecha de referencia.</param>
    /// <returns>True si la fecha de vencimiento es anterior a hoy.</returns>
    public bool IsExpired(DateOnly today) => DaysRemaining(today) < 0;

    /// <summary>Reinicia la fecha de vencimiento (por ejemplo, tras una recompra).</summary>
    /// <param name="newExpiresOn">Nueva fecha de vencimiento.</param>
    public void Renew(DateOnly newExpiresOn) => ExpiresOn = newExpiresOn;
}