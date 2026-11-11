using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using SpriteGame.Application.Dtos;
using SpriteGame.Application.Responses;

namespace SpriteGame.Application.Features.Sprites.GetSprite;

public static class GetSpriteEndpoint
{
    public static RouteGroupBuilder MapGetSpriteEndpoint(this RouteGroupBuilder endpointGroupBuilder)
    {
        endpointGroupBuilder.MapGet("/{id}", HandleRequest).WithName(SpriteEndpointConstants.GetSprite);
        return endpointGroupBuilder;
    }
    
    private static async Task<IResult> HandleRequest([FromRoute] Guid id, GetSpriteUseCase useCase, CancellationToken ct)
    {
        var spriteDto = await useCase.Handle(id, ct);
        
        return spriteDto == null 
            ? Results.NotFound() 
            : Results.Ok(new GetEntityResponse<SpriteDto>(spriteDto));
    }
}