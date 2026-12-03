using SpriteGame.Application.Dtos;
using SpriteGame.Application.Features.Generic.GetEntity;
using SpriteGame.Application.Mappers;
using SpriteGame.Application.Services;
using SpriteGame.Domain.Entities.Assets;
using SpriteGame.Persistence.Repositories;

namespace Editor.Features.Assets.GetAsset;

public class GetAssetUseCase(
    FileStorageService fileStorageService,
    IEntityRepository<Asset> assetRepository    
) : IGetEntityUseCase<AssetDto> {
    public async Task<AssetDto?> Handle(Guid animationSetId, CancellationToken ct)
    {
        var assetEntity = await assetRepository.GetByIdAsync(animationSetId);
        if (assetEntity == null)
        {
            await Console.Error.WriteLineAsync($"Asset entity with id {animationSetId} not found.");
            return null;
        }

        string fileAsBase64;

        try
        {
            fileAsBase64 = await fileStorageService.GetFileAsBase64(assetEntity.Path, ct);
        }
        catch (FileNotFoundException)
        {
            await Console.Error.WriteLineAsync($"File {animationSetId} not found at path {assetEntity.Path}.");
            return null;
        }

        return assetEntity.ToAssetDto(fileAsBase64); 
    }
}