using Editor.Features.Assets;
using Editor.Features.Sprites;

namespace Editor.Features;

public static class EndpointRouteBuilderExtensions
{
    public static void MapEndpoints(this IEndpointRouteBuilder endpointBuilder)
    {
        var baseApiRoute = endpointBuilder.MapGroup("/api");

        baseApiRoute.MapAssetEndpoints()
            .MapSpriteEndpoints()
            .DisableAntiforgery();
    }
}