using Editor.Features.AnimationSets.Requests;
using Microsoft.AspNetCore.Mvc;
using SpriteGame.Application.Responses;
using SpriteGame.Domain.Constants;
using SpriteGame.Persistence.Exceptions;

namespace Editor.Features.AnimationSets.PostAnimationSet;

public static class PostAnimationSetEndpoint
{
    public static RouteGroupBuilder MapPostAnimationSetEndpoint(this RouteGroupBuilder endpointGroupBuilder)
    {
        endpointGroupBuilder.MapPost("/", HandleRequest);
        return endpointGroupBuilder;
    }

    private static async Task<IResult> HandleRequest([FromBody] AnimationSetRequest request, PostAnimationSetUseCase useCase, CancellationToken ct)
    {
        Guid newId;
        try
        {
            newId = await useCase.Handle(request, ct);
        }
        catch (EntityNotFoundException ex)
        {
            return Results.Problem(ex.Message);
        }
        
        return Results.CreatedAtRoute(
            EndpointNameConstants.GetSprite,
            new { id = newId },
            new PostEntityResponse(newId)
        );
    }
}