namespace Kduca.Contracts.Requests;

/// <summary>Petición para crear un espacio.</summary>
/// <param name="Name">Nombre del espacio.</param>
/// <param name="IsShared">True si se comparte con código.</param>
public record CreateSpaceRequest(string Name, bool IsShared);