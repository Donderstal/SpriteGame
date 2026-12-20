using Editor.Features.AnimationSets;
using Editor.Features.Assets;
using Editor.Features.Sprites;
using SpriteGame.Application.Features.Files;

namespace Editor.Features;

public static class EndpointRouteBuilderExtensions
{
    public static void MapEndpoints(this IEndpointRouteBuilder endpointBuilder)
    {
        var baseApiRoute = endpointBuilder.MapGroup("/api");

        baseApiRoute.MapAnimationSetEndpoints()
            .MapAssetEndpoints()
            .MapFileEndpoints()
            .MapSpriteEndpoints()
            .DisableAntiforgery();
    }
}