using Kduca.Application.Models;
using Kduca.Application.Services;
using Kduca.Application.Tests.Fakes;
using Kduca.Core.Domain.Entities;
using Kduca.Core.Domain.Enums;
using Microsoft.Extensions.Time.Testing;
using Xunit;

namespace Kduca.Application.Tests.Services;

/// <summary>Pruebas de los casos de uso de elementos, con repositorio y reloj falsos.</summary>
public class ItemServiceTests
{
    /// <summary>Espacio de referencia para todas las pruebas.</summary>
    private static readonly Guid SpaceId = Guid.NewGuid();

    /// <summary>Hoy fijado a 26/11/2026 a las 12:00 UTC.</summary>
    private static readonly DateTimeOffset Now = new(2026, 11, 26, 12, 0, 0, TimeSpan.Zero);

    /// <summary>Crea el servicio con dependencias falsas y devuelve también los dobles para verificarlos.</summary>
    private static (ItemService Service, FakeItemRepository Repo, FakeUnitOfWork Uow) CreateService()
    {
        var repo = new FakeItemRepository();
        var uow = new FakeUnitOfWork();
        var clock = new FakeTimeProvider(Now);
        return (new ItemService(repo, uow, clock), repo, uow);
    }

    /// <summary>Añade un elemento directamente al repositorio falso.</summary>
    /// <param name="repo">Repositorio falso.</param>
    /// <param name="name">Nombre del elemento.</param>
    /// <param name="expiresOn">Fecha de vencimiento.</param>
    private static Item Seed(FakeItemRepository repo, string name, DateOnly expiresOn)
    {
        var item = new Item(SpaceId, name, ItemCategory.Producto, expiresOn, 2);
        repo.Items.Add(item);
        return item;
    }

    /// <summary>Ordenar por "próximos" deja primero el que vence antes.</summary>
    [Fact]
    public async Task GetItemsAsync_SoonestFirst_OrdersByExpiryAscending()
    {
        var (service, repo, _) = CreateService();
        Seed(repo, "Lejano", new DateOnly(2027, 3, 1));
        Seed(repo, "Cercano", new DateOnly(2026, 11, 28));

        var result = await service.GetItemsAsync(SpaceId, ItemSort.ExpiresSoonest, CancellationToken.None);

        Assert.Equal(new[] { "Cercano", "Lejano" }, result.Select(r => r.Item.Name));
    }

    /// <summary>Ordenar por "lejanos" deja primero el que tiene más duración por delante.</summary>
    [Fact]
    public async Task GetItemsAsync_LatestFirst_OrdersByExpiryDescending()
    {
        var (service, repo, _) = CreateService();
        Seed(repo, "Cercano", new DateOnly(2026, 11, 28));
        Seed(repo, "Lejano", new DateOnly(2027, 3, 1));

        var result = await service.GetItemsAsync(SpaceId, ItemSort.ExpiresLatest, CancellationToken.None);

        Assert.Equal(new[] { "Lejano", "Cercano" }, result.Select(r => r.Item.Name));
    }

    /// <summary>Ordenar por nombre es alfabético.</summary>
    [Fact]
    public async Task GetItemsAsync_ByName_OrdersAlphabetically()
    {
        var (service, repo, _) = CreateService();
        Seed(repo, "Yogur", new DateOnly(2026, 12, 1));
        Seed(repo, "Arroz", new DateOnly(2026, 12, 1));

        var result = await service.GetItemsAsync(SpaceId, ItemSort.Name, CancellationToken.None);

        Assert.Equal(new[] { "Arroz", "Yogur" }, result.Select(r => r.Item.Name));
    }

    /// <summary>Los días restantes se calculan respecto al reloj inyectado, no a la fecha real.</summary>
    [Fact]
    public async Task GetItemsAsync_CalculatesDaysFromInjectedClock()
    {
        var (service, repo, _) = CreateService();
        Seed(repo, "Leche", new DateOnly(2026, 12, 5));

        var result = await service.GetItemsAsync(SpaceId, ItemSort.ExpiresSoonest, CancellationToken.None);

        Assert.Equal(9, result.Single().DaysRemaining);
        Assert.False(result.Single().IsExpired);
    }

    /// <summary>Añadir un elemento lo guarda una vez y devuelve su estado calculado.</summary>
    [Fact]
    public async Task AddItemAsync_SavesItemAndReturnsSummary()
    {
        var (service, repo, uow) = CreateService();

        var summary = await service.AddItemAsync(SpaceId, "Leche", ItemCategory.Producto,
            new DateOnly(2026, 12, 5), 2, CancellationToken.None);

        Assert.Single(repo.Items);
        Assert.Equal(1, uow.SaveCount);
        Assert.Equal(9, summary.DaysRemaining);
    }

    /// <summary>Un nombre vacío no se guarda y lanza una excepción de validación.</summary>
    [Fact]
    public async Task AddItemAsync_EmptyName_ThrowsAndDoesNotSave()
    {
        var (service, repo, uow) = CreateService();

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.AddItemAsync(SpaceId, "", ItemCategory.Otro, new DateOnly(2026, 12, 5), 2, CancellationToken.None));

        Assert.Empty(repo.Items);
        Assert.Equal(0, uow.SaveCount);
    }

    /// <summary>Renovar un elemento existente cambia su fecha y guarda.</summary>
    [Fact]
    public async Task RenewItemAsync_ExistingItem_UpdatesDateAndReturnsTrue()
    {
        var (service, repo, uow) = CreateService();
        var item = Seed(repo, "Leche", new DateOnly(2026, 11, 20));

        var ok = await service.RenewItemAsync(item.Id, new DateOnly(2027, 1, 15), CancellationToken.None);

        Assert.True(ok);
        Assert.Equal(new DateOnly(2027, 1, 15), item.ExpiresOn);
        Assert.Equal(1, uow.SaveCount);
    }

    /// <summary>Renovar un elemento que no existe devuelve false y no guarda.</summary>
    [Fact]
    public async Task RenewItemAsync_UnknownItem_ReturnsFalse()
    {
        var (service, _, uow) = CreateService();

        var ok = await service.RenewItemAsync(Guid.NewGuid(), new DateOnly(2027, 1, 1), CancellationToken.None);

        Assert.False(ok);
        Assert.Equal(0, uow.SaveCount);
    }

    /// <summary>Eliminar un elemento existente lo quita del repositorio.</summary>
    [Fact]
    public async Task DeleteItemAsync_ExistingItem_RemovesIt()
    {
        var (service, repo, _) = CreateService();
        var item = Seed(repo, "Leche", new DateOnly(2026, 12, 1));

        var ok = await service.DeleteItemAsync(item.Id, CancellationToken.None);

        Assert.True(ok);
        Assert.Empty(repo.Items);
    }
}