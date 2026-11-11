using Microsoft.AspNetCore.Mvc;
using SpriteGame.Application.Dtos;
using SpriteGame.Application.Responses;

namespace Editor.Features.Assets.GetAsset;

public static class GetAssetEndpoint
{
    public static RouteGroupBuilder MapGetAssetEndpoint(this RouteGroupBuilder endpointGroupBuilder)
    {
        endpointGroupBuilder.MapGet("/{id}", HandleRequest).WithName(AssetEndpointConstants.GetAsset);
        return endpointGroupBuilder;
    }
    
    private static async Task<IResult> HandleRequest([FromRoute] Guid id, GetAssetUseCase useCase, CancellationToken ct)
    {
        var assetDto = await useCase.Handle(id, ct);
        
        return assetDto == null 
            ? Results.NotFound() 
            : Results.Ok(new GetEntityResponse<AssetDto>(assetDto));
    }
}