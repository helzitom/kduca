using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Kduca.Api.Errors;

/// <summary>Convierte las violaciones de reglas de negocio (ArgumentException) en respuestas 400.</summary>
public sealed class ArgumentExceptionHandler : IExceptionHandler
{
    /// <summary>Intenta responder a la excepción con un error 400 y su mensaje.</summary>
    /// <param name="httpContext">Contexto de la petición.</param>
    /// <param name="exception">Excepción capturada.</param>
    /// <param name="ct">Token de cancelación.</param>
    /// <returns>True si la excepción fue gestionada; false para dejarla pasar.</returns>
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken ct)
    {
        // Solo gestiona errores de validación; el resto sigue su curso
        if (exception is not ArgumentException argumentException) return false;

        httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
        await httpContext.Response.WriteAsJsonAsync(new ProblemDetails
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "Solicitud no válida",
            Detail = argumentException.Message
        }, ct);

        return true;
    }
}