using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.StaticFiles;
using SpriteGame.Domain.Constants;

namespace SpriteGame.Application.Features.Files.DownloadFile;

public static class DownloadFileEndpoint
{
    public static RouteGroupBuilder MapDownloadFileEndpoint(this RouteGroupBuilder endpointGroupBuilder)
    {
        endpointGroupBuilder.MapGet("/{id}", HandleRequest).WithName(EndpointNameConstants.DownloadFile);
        return endpointGroupBuilder;
    }

    private static async Task<IResult> HandleRequest([FromRoute] Guid id, DownloadFileUseCase useCase,
        CancellationToken ct)
    {
        var asset = await useCase.Handle(id, ct);
        if (asset == null)
            return Results.NotFound();
        
        var provider = new FileExtensionContentTypeProvider();
        var mime = provider.TryGetContentType(asset.Name, out var m) ? m : "application/octet-stream";
        
        return Results.File(asset.Path, mime, asset.Name, enableRangeProcessing: true);
    }
}