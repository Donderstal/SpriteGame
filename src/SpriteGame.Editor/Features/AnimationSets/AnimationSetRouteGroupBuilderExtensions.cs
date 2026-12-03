using Editor.Features.AnimationSets.DeleteAnimationSet;
using Editor.Features.AnimationSets.PostAnimationSet;
using Editor.Features.AnimationSets.PutAnimationSet;
using SpriteGame.Application.Dtos;
using SpriteGame.Application.Features.AnimationSets.GetAnimationSet;
using SpriteGame.Application.Features.Generic.DeleteEntity;
using SpriteGame.Application.Features.Generic.GetEntity;
using SpriteGame.Domain.Constants;

namespace Editor.Features.AnimationSets;

public static class AnimationSetRouteGroupBuilderExtensions
{
    public static RouteGroupBuilder MapAnimationSetEndpoints(this RouteGroupBuilder builder)
    {
        builder.MapGroup("/animation-sets")
            .MapDeleteEndpoint<DeleteAnimationSetUseCase>()
            .MapGetEndpoint<GetAnimationSetUseCase, AnimationSetDto>(EndpointNameConstants.GetAnimationSet)
            .MapPostAnimationSetEndpoint()
            .MapPutAnimationSetEndpoint();
            
        return builder;
    }
}