using Kduca.Core.Domain.Entities;
using Kduca.Core.Domain.Enums;
using Xunit;

namespace Kduca.Application.Tests.Domain;

/// <summary>Pruebas del cálculo de días restantes y del estado de vencimiento de Item.</summary>
public class ItemTests
{
    /// <summary>Fecha de referencia fija para todas las pruebas.</summary>
    private static readonly DateOnly Today = new(2026, 11, 26);

    /// <summary>Crea un elemento que vence en la fecha indicada.</summary>
    /// <param name="expiresOn">Fecha de vencimiento.</param>
    private static Item ItemExpiringOn(DateOnly expiresOn) =>
        new(Guid.NewGuid(), "Leche", ItemCategory.Producto, expiresOn, 2);

    /// <summary>Un elemento que vence hoy tiene cero días y todavía no está vencido.</summary>
    [Fact]
    public void DaysRemaining_ExpiresToday_ReturnsZero()
    {
        var item = ItemExpiringOn(Today);

        Assert.Equal(0, item.DaysRemaining(Today));
        Assert.False(item.IsExpired(Today));
    }

    /// <summary>Un elemento que vence mañana tiene un día restante.</summary>
    [Fact]
    public void DaysRemaining_ExpiresTomorrow_ReturnsOne()
    {
        var item = ItemExpiringOn(Today.AddDays(1));

        Assert.Equal(1, item.DaysRemaining(Today));
        Assert.False(item.IsExpired(Today));
    }

    /// <summary>Un elemento que venció ayer tiene un día negativo y está vencido.</summary>
    [Fact]
    public void DaysRemaining_ExpiredYesterday_ReturnsNegativeOne()
    {
        var item = ItemExpiringOn(Today.AddDays(-1));

        Assert.Equal(-1, item.DaysRemaining(Today));
        Assert.True(item.IsExpired(Today));
    }

    /// <summary>Renovar cambia la fecha de vencimiento y, con ello, los días restantes.</summary>
    [Fact]
    public void Renew_UpdatesExpiryDate()
    {
        var item = ItemExpiringOn(Today.AddDays(-5));

        item.Renew(Today.AddDays(30));

        Assert.Equal(30, item.DaysRemaining(Today));
        Assert.False(item.IsExpired(Today));
    }

    /// <summary>El nombre vacío no es válido.</summary>
    [Fact]
    public void Constructor_EmptyName_Throws()
    {
        Assert.Throws<ArgumentException>(() =>
            new Item(Guid.NewGuid(), "   ", ItemCategory.Otro, Today, 1));
    }

    /// <summary>Los días de aviso negativos no son válidos.</summary>
    [Fact]
    public void Constructor_NegativeNotifyDays_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new Item(Guid.NewGuid(), "Leche", ItemCategory.Otro, Today, -1));
    }
}