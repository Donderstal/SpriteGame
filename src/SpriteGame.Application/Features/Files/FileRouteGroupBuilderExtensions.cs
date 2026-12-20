using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using SpriteGame.Application.Features.Files.DownloadFile;

namespace SpriteGame.Application.Features.Files;

public static class FileRouteGroupBuilderExtensions
{
    public static RouteGroupBuilder MapFileEndpoints(this RouteGroupBuilder builder)
    {
        builder.MapGroup("/files")
            .MapDownloadFileEndpoint();
            
        return builder;
    }
}