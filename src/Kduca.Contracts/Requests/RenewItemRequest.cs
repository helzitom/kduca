namespace Kduca.Contracts.Requests;

/// <summary>Petición para reiniciar la fecha de vencimiento de un elemento.</summary>
/// <param name="NewExpiresOn">Nueva fecha de vencimiento.</param>
public record RenewItemRequest(DateOnly NewExpiresOn);