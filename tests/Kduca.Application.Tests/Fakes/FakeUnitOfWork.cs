using Kduca.Application.Ports.Output;

namespace Kduca.Application.Tests.Fakes;

/// <summary>Unidad de trabajo falsa que solo cuenta cuántas veces se guardó.</summary>
public class FakeUnitOfWork : IUnitOfWork
{
    /// <summary>Número de veces que se llamó a SaveChangesAsync.</summary>
    public int SaveCount { get; private set; }

    /// <summary>Registra un guardado sin persistir nada.</summary>
    /// <param name="ct">Token de cancelación.</param>
    public Task SaveChangesAsync(CancellationToken ct)
    {
        SaveCount++;
        return Task.CompletedTask;
    }
}