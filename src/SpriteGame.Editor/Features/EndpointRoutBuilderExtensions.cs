using Editor.Features.Assets.DeleteAsset;
using Editor.Features.Assets.GetAsset;
using Editor.Features.Assets.GetAssetsByType;
using Editor.Features.Assets.PostAsset;
using Editor.Features.Sprites.DeleteSprite;
using Editor.Features.Sprites.PostSprite;
using Editor.Features.Sprites.PutSprite;

namespace Editor.Features;

public static class EndpointRoutBuilderExtensions
{
    public static void MapEndpoints(this IEndpointRouteBuilder endpointBuilder)
    {
        var baseApiRoute = endpointBuilder.MapGroup("/api");

        baseApiRoute.AddAssetEndpoints();
        baseApiRoute.AddSpriteEndpoints();
    }

    private static void AddAssetEndpoints(this RouteGroupBuilder baseApiRoute)
    {
        var imagesGroup = baseApiRoute.MapGroup("/assets");
        
        imagesGroup
            .MapDeleteAssetEndpoint()
            .MapGetAssetEndpoint()
            .MapGetAssetsByTypeEndpoint()
            .MapPostAssetEndpoint()
            .DisableAntiforgery();
    }

    private static void AddSpriteEndpoints(this RouteGroupBuilder baseApiRoute)
    {
        var spritesGroup = baseApiRoute.MapGroup("/sprites");

        spritesGroup
            .MapDeleteSpriteEndpoint()
            .MapPostSpriteEndpoint()
            .MapPutSpriteEndpoint()
            .DisableAntiforgery();
    }
}