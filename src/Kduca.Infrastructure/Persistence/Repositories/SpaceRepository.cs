using Kduca.Application.Ports.Output;
using Kduca.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Kduca.Infrastructure.Persistence.Repositories;

/// <summary>Adaptador del puerto ISpaceRepository usando EF Core.</summary>
/// <param name="db">Contexto de base de datos.</param>
public class SpaceRepository(KducaDbContext db) : ISpaceRepository
{
    /// <summary>Busca un espacio por su identificador.</summary>
    /// <param name="id">Identificador del espacio.</param>
    /// <param name="ct">Token de cancelación.</param>
    public Task<Space?> GetByIdAsync(Guid id, CancellationToken ct) =>
        db.Spaces.FirstOrDefaultAsync(s => s.Id == id, ct);

    /// <summary>Busca un espacio por su código de invitación.</summary>
    /// <param name="code">Código normalizado.</param>
    /// <param name="ct">Token de cancelación.</param>
    public Task<Space?> GetByShareCodeAsync(string code, CancellationToken ct) =>
        db.Spaces.FirstOrDefaultAsync(s => s.ShareCode == code, ct);

    /// <summary>Registra un espacio nuevo en el contexto.</summary>
    /// <param name="space">Espacio a registrar.</param>
    /// <param name="ct">Token de cancelación.</param>
    public async Task AddAsync(Space space, CancellationToken ct) =>
        await db.Spaces.AddAsync(space, ct);
}