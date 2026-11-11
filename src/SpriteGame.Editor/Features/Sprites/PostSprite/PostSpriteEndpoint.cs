using Microsoft.AspNetCore.Mvc;
using SpriteGame.Application.Features.Sprites;
using SpriteGame.Application.Responses;
using SpriteGame.Persistence.Exceptions;

namespace Editor.Features.Sprites.PostSprite;

public static class PostSpriteEndpoint
{
    public static RouteGroupBuilder MapPostSpriteEndpoint(this RouteGroupBuilder endpointGroupBuilder)
    {
        endpointGroupBuilder.MapPost("/", HandleRequest);
        return endpointGroupBuilder;
    }

    private static async Task<IResult> HandleRequest([FromBody] UpsertSpriteRequest request, PostSpriteUseCase useCase, CancellationToken ct)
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
            SpriteEndpointConstants.GetSprite,
            new { id = newId },
            new PostEntityResponse(newId)
        );
    }
}