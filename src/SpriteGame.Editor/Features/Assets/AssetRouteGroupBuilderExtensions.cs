using Editor.Features.Assets.DeleteAsset;
using Editor.Features.Assets.GetAsset;
using Editor.Features.Assets.GetAssets;
using Editor.Features.Assets.GetAssetsByType;
using Editor.Features.Assets.PostAsset;
using SpriteGame.Application.Dtos;
using SpriteGame.Application.Features.Generic.DeleteEntity;
using SpriteGame.Application.Features.Generic.GetEntities;
using SpriteGame.Application.Features.Generic.GetEntity;
using SpriteGame.Domain.Constants;

namespace Editor.Features.Assets;

public static class AssetRouteGroupBuilderExtensions
{
    public static RouteGroupBuilder MapAssetEndpoints(this RouteGroupBuilder builder)
    {
        builder.MapGroup("/assets")
            .MapDeleteEndpoint<DeleteAssetUseCase>()
            .MapGetAllEndpoint<GetAssetsUseCase, List<AssetDto>>()
            .MapGetEndpoint<GetAssetUseCase, AssetDto>(EndpointNameConstants.GetAsset)
            .MapGetAssetsByTypeEndpoint()
            .MapPostAssetEndpoint();
            
        return builder;
    }
}