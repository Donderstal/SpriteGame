using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using SpriteGame.Application.Dtos;
using SpriteGame.Application.Responses;

namespace SpriteGame.Application.Features.Animations.GetAnimation;

public static class GetAnimationEndpoint
{
    public static RouteGroupBuilder MapGetAnimationEndpoint(this RouteGroupBuilder builder)
    {
        builder.MapGet("/{animationId}", HandleRequest).WithName(AnimationEndpointConstants.GetAnimation);
        return builder;
    }

    private static async Task<IResult> HandleRequest([FromRoute] Guid spriteId, GetAnimationUseCase useCase,
        CancellationToken ct)
    {
        var animationDto = await useCase.Handle(spriteId, ct);
        
        return animationDto == null
            ? Results.NotFound()
            : Results.Ok(new GetEntityResponse<AnimationDto>(animationDto));
    }
}