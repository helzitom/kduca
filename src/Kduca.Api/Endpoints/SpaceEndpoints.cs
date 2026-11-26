using Kduca.Api.Mapping;
using Kduca.Application.Services;
using Kduca.Contracts.Requests;

namespace Kduca.Api.Endpoints;

/// <summary>Rutas HTTP de los espacios.</summary>
public static class SpaceEndpoints
{
    /// <summary>Registra las rutas de espacios dentro del grupo indicado.</summary>
    /// <param name="api">Grupo base /api.</param>
    /// <returns>El mismo grupo, para encadenar llamadas.</returns>
    public static RouteGroupBuilder MapSpaceEndpoints(this RouteGroupBuilder api)
    {
        var spaces = api.MapGroup("/spaces").WithTags("Spaces");

        spaces.MapPost("", CreateSpace);
        spaces.MapPost("/join", JoinSpace);
        spaces.MapPost("/{id:guid}/share", EnableSharing);

        return api;
    }

    /// <summary>Crea un espacio privado o compartido.</summary>
    /// <param name="request">Datos del espacio.</param>
    /// <param name="service">Caso de uso de espacios.</param>
    /// <param name="ct">Token de cancelación.</param>
    private static async Task<IResult> CreateSpace(CreateSpaceRequest request, SpaceService service, CancellationToken ct)
    {
        var space = await service.CreateSpaceAsync(request.Name, request.IsShared, ct);
        return Results.Created($"/api/spaces/{space.Id}", space.ToResponse());
    }

    /// <summary>Une al usuario a un espacio compartido mediante su código.</summary>
    /// <param name="request">Código de invitación.</param>
    /// <param name="service">Caso de uso de espacios.</param>
    /// <param name="ct">Token de cancelación.</param>
    private static async Task<IResult> JoinSpace(JoinSpaceRequest request, SpaceService service, CancellationToken ct)
    {
        var space = await service.JoinSpaceAsync(request.Code, ct);
        return space is null
            ? Results.NotFound("Código no válido.")
            : Results.Ok(space.ToResponse());
    }

    /// <summary>Activa o regenera el código de un espacio.</summary>
    /// <param name="id">Identificador del espacio.</param>
    /// <param name="service">Caso de uso de espacios.</param>
    /// <param name="ct">Token de cancelación.</param>
    private static async Task<IResult> EnableSharing(Guid id, SpaceService service, CancellationToken ct)
    {
        var space = await service.EnableSharingAsync(id, ct);
        return space is null ? Results.NotFound() : Results.Ok(space.ToResponse());
    }
}