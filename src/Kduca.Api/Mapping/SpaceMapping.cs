using Kduca.Contracts.Responses;
using Kduca.Core.Domain.Entities;

namespace Kduca.Api.Mapping;

/// <summary>Conversiones entre el dominio y los contratos de espacios.</summary>
public static class SpaceMapping
{
    /// <summary>Convierte un espacio del dominio en la respuesta HTTP.</summary>
    /// <param name="space">Espacio del dominio.</param>
    /// <returns>Respuesta lista para serializar en JSON.</returns>
    public static SpaceResponse ToResponse(this Space space) =>
        new(space.Id, space.Name, space.IsShared, space.ShareCode);
}