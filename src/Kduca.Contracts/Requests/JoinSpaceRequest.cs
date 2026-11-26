namespace Kduca.Contracts.Requests;

/// <summary>Petición para unirse a un espacio compartido.</summary>
/// <param name="Code">Código de invitación, por ejemplo "KD-1A2B3C".</param>
public record JoinSpaceRequest(string Code);