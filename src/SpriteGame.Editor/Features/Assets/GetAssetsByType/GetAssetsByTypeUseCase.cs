using SpriteGame.Application.Dtos;
using SpriteGame.Application.Mappers;
using SpriteGame.Application.Services;
using SpriteGame.Domain.Entities.Assets;
using SpriteGame.Persistence.Repositories;

namespace Editor.Features.Assets.GetAssetsByType;

public class GetAssetsByTypeUseCase(
    IEntityRepository<Asset> assetRepository        
) {
    public async Task<List<AssetDto>> Handle(GetAssetsByTypeRequest useCase, CancellationToken ct)
    {
        var assetEntities = await assetRepository.GetByExpressionAsync(asset => asset.Type == useCase.AssetType);
        
        return [.. assetEntities.Select(assetEntity => assetEntity.ToAssetDto())];
    }
}