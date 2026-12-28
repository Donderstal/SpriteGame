using SpriteGame.Application.Dtos;
using SpriteGame.Application.Features.Generic.GetEntities;
using SpriteGame.Application.Mappers;
using SpriteGame.Domain.Entities.Assets;
using SpriteGame.Persistence.Repositories;

namespace Editor.Features.Assets.GetAssets;

public class GetAssetsUseCase(
    IEntityRepository<Asset> assetRepository
) : IGetEntitiesUseCase<List<AssetDto>> {
    public async Task<List<AssetDto>> Handle(Guid id, CancellationToken ct)
    {
        var assetEntity = await assetRepository.GetAllAsync();
        return [..assetEntity.Select(asset => asset.ToAssetDto())];
    }
}