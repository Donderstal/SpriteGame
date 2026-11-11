using Editor.Mappers;
using SpriteGame.Domain.Entities.Assets;
using SpriteGame.Domain.Entities.Sprites;
using SpriteGame.Persistence.Exceptions;
using SpriteGame.Persistence.Repositories;

namespace Editor.Features.Sprites.PostSprite;

public class PostSpriteUseCase(
    IEntityRepository<Asset> assetRepository,
    IEntityRepository<Sprite> spriteRepository
) {
    public async Task<Guid> Handle(UpsertSpriteRequest request, CancellationToken ct)
    {
        var spriteSheet = await assetRepository.GetByIdAsync(request.SpriteSheetId);
        if (spriteSheet == null)
        {
            throw new EntityNotFoundException("Sprite sheet does not exist");
        }

        var sprite = request.ToSprite();
        
        var id = spriteRepository.Add(sprite);
        await spriteRepository.SaveChangesAsync(ct);
        
        return id;
    }
}