using Microsoft.AspNetCore.Mvc;
using SpriteGame.Persistence.Exceptions;

namespace Editor.Features.Sprites.PutSprite;

public static class PutSpriteEndpoint
{
    public static RouteGroupBuilder MapPutSpriteEndpoint(this RouteGroupBuilder endpointGroupBuilder)
    {
        endpointGroupBuilder.MapPut("/{spriteId}", HandleRequest);
        return endpointGroupBuilder;
    }

    private static async Task<IResult> HandleRequest([FromRoute] Guid spriteId, [FromBody] UpsertSpriteRequest request, PutSpriteUseCase useCase, CancellationToken ct)
    {
        try
        {
            await useCase.Handle(spriteId, request, ct);
        }
        catch (EntityNotFoundException ex)
        {
            return Results.Problem(ex.Message);
        }
        
        return Results.Ok();
    }
}