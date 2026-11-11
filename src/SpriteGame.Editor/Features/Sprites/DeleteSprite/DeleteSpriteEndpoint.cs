using Microsoft.AspNetCore.Mvc;

namespace Editor.Features.Sprites.DeleteSprite;

public static class DeleteSpriteEndpoint
{
    public static RouteGroupBuilder MapDeleteSpriteEndpoint(this RouteGroupBuilder endpointGroupBuilder)
    {
        endpointGroupBuilder.MapDelete("/{spriteId}", HandleRequest);
        return endpointGroupBuilder;
    }

    private static async Task<IResult> HandleRequest([FromRoute] Guid spriteId, DeleteSpriteUseCase useCase, CancellationToken ct)
    {
        var deletedFile = await useCase.Handle(spriteId, ct);
        
        return deletedFile 
            ? Results.Ok()
            : Results.NotFound();
    }
}