namespace Kduca.Contracts.Responses;

/// <summary>Datos de un espacio devueltos por la API.</summary>
/// <param name="Id">Identificador del espacio.</param>
/// <param name="Name">Nombre del espacio.</param>
/// <param name="IsShared">Indica si está compartido.</param>
/// <param name="ShareCode">Código de invitación, o null.</param>
public record SpaceResponse(Guid Id, string Name, bool IsShared, string? ShareCode);