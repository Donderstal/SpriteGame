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
    public async Task<AssetDto?> Handle(Guid id, CancellationToken ct)
    {
        var assetEntity = await assetRepository.GetByIdAsync(id);
        
        if (assetEntity == null)
        {
            await Console.Error.WriteLineAsync($"Asset entity with id {id} not found.");
            return null;
        }
        
        fileStorageService.ValidateFileExists(assetEntity.Path);
        return assetEntity.ToAssetDto();
    }
}