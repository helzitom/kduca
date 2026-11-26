using Kduca.Application.Ports.Output;
using Kduca.Core.Domain.Entities;

namespace Kduca.Application.Services;

/// <summary>Casos de uso de los espacios: crear, unirse y compartir.</summary>
/// <param name="spaces">Puerto de persistencia de espacios.</param>
/// <param name="unitOfWork">Puerto que confirma los cambios.</param>
public class SpaceService(ISpaceRepository spaces, IUnitOfWork unitOfWork)
{
    /// <summary>Crea un espacio privado o compartido.</summary>
    /// <param name="name">Nombre del espacio.</param>
    /// <param name="isShared">True si se comparte con código.</param>
    /// <param name="ct">Token de cancelación.</param>
    /// <returns>El espacio creado.</returns>
    public async Task<Space> CreateSpaceAsync(string name, bool isShared, CancellationToken ct)
    {
        var space = new Space(name, isShared);

        await spaces.AddAsync(space, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return space;
    }

    /// <summary>Busca un espacio compartido por su código.</summary>
    /// <param name="code">Código introducido por el usuario.</param>
    /// <param name="ct">Token de cancelación.</param>
    /// <returns>El espacio, o null si el código no es válido o el espacio no es compartido.</returns>
    public async Task<Space?> JoinSpaceAsync(string code, CancellationToken ct)
    {
        // Normaliza el código para que no importen mayúsculas ni espacios
        var normalized = code.Trim().ToUpperInvariant();

        var space = await spaces.GetByShareCodeAsync(normalized, ct);
        return space is { IsShared: true } ? space : null;
    }

    /// <summary>Activa el compartir de un espacio. Si ya estaba compartido, conserva su código.</summary>
    /// <param name="spaceId">Espacio a compartir.</param>
    /// <param name="ct">Token de cancelación.</param>
    /// <returns>El espacio actualizado, o null si no existe pss</returns>
    public async Task<Space?> EnableSharingAsync(Guid spaceId, CancellationToken ct)
    {
        var space = await spaces.GetByIdAsync(spaceId, ct);
        if (space is null) return null;

        // Solo genera código si el espacio aún no está compartido
        if (!space.IsShared)
        {
            space.EnableSharing();
            await unitOfWork.SaveChangesAsync(ct);
        }

        return space;
    }
}