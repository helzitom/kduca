namespace Kduca.Application.Ports.Output;

/// <summary>Puerto que confirma los cambios pendientes en una sola operación.</summary>
public interface IUnitOfWork
{
    /// <summary>Guarda todos los cambios pendientes.</summary>
    /// <param name="ct">Token de cancelación.</param>
    Task SaveChangesAsync(CancellationToken ct);
}