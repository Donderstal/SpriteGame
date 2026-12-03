using Editor.Features.AnimationSets.Requests;
using Microsoft.AspNetCore.Mvc;
using SpriteGame.Persistence.Exceptions;

namespace Editor.Features.AnimationSets.PutAnimationSet;

public static class PutAnimationSetEndpoint
{
    public static RouteGroupBuilder MapPutAnimationSetEndpoint(this RouteGroupBuilder endpointGroupBuilder)
    {
        endpointGroupBuilder.MapPut("/{animationSetId}", HandleRequest);
        return endpointGroupBuilder;
    }

    private static async Task<IResult> HandleRequest([FromRoute] Guid animationSetId, [FromBody] AnimationSetRequest request, PutAnimationSetUseCase useCase, CancellationToken ct)
    {
        try
        {
            await useCase.Handle(animationSetId, request, ct);
        }
        catch (EntityNotFoundException ex)
        {
            return Results.Problem(ex.Message);
        }
        
        return Results.Ok();
    }
}