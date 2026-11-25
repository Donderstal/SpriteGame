using Editor.Features.Sprites.DeleteSprite;
using Editor.Features.Sprites.PostSprite;
using Editor.Features.Sprites.PutSprite;
using SpriteGame.Application.Dtos;
using SpriteGame.Application.Features.Generic.DeleteEntity;
using SpriteGame.Application.Features.Generic.GetEntity;
using SpriteGame.Application.Features.Sprites.GetSprite;
using SpriteGame.Domain.Constants;

namespace Editor.Features.Sprites;

public static class SpriteRouteGroupBuilderExtensions
{
    public static RouteGroupBuilder MapSpriteEndpoints(this RouteGroupBuilder builder)
    {
        builder.MapGroup("/sprites")
            .MapDeleteEndpoint<DeleteSpriteUseCase>()
            .MapGetEndpoint<GetSpriteUseCase, SpriteDto>(EndpointNameConstants.GetSprite)
            .MapPostSpriteEndpoint()
            .MapPutSpriteEndpoint();
            
        return builder;
    }
}