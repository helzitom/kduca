namespace Kduca.Api.Time;

/// <summary>Reloj que calcula "hoy" en la zona horaria de Perú aunque el servidor esté en UTC.</summary>
public sealed class LimaTimeProvider : TimeProvider
{
    /// <summary>Zona horaria de referencia para la fecha actual.</summary>
    public override TimeZoneInfo LocalTimeZone { get; } =
        TimeZoneInfo.FindSystemTimeZoneById("America/Lima");
}