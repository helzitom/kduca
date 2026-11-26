using Kduca.Core.Domain.Entities;

namespace Kduca.Application.Ports.Output;

/// <summary>Puerto de persistencia para espacios.</summary>
public interface ISpaceRepository
{
    /// <summary>Obtiene un espacio por su identificador.</summary>
    /// <param name="id">Identificador del espacio.</param>
    /// <param name="ct">Token de cancelación.</param>
    /// <returns>El espacio, o null si no existe.</returns>
    Task<Space?> GetByIdAsync(Guid id, CancellationToken ct);

    /// <summary>Obtiene un espacio por su código de invitación.</summary>
    /// <param name="code">Código normalizado (mayúsculas, sin espacios).</param>
    /// <param name="ct">Token de cancelación.</param>
    /// <returns>El espacio, o null si no existe.</returns>
    Task<Space?> GetByShareCodeAsync(string code, CancellationToken ct);

    /// <summary>Registra un espacio nuevo.</summary>
    /// <param name="space">Espacio a registrar.</param>
    /// <param name="ct">Token de cancelación.</param>
    Task AddAsync(Space space, CancellationToken ct);
}