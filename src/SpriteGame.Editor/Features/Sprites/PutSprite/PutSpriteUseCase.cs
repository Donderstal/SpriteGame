using SpriteGame.Domain.Entities.Assets;
using SpriteGame.Domain.Entities.Sprites;
using SpriteGame.Persistence.Exceptions;
using SpriteGame.Persistence.Repositories;

namespace Editor.Features.Sprites.PutSprite;

public class PutSpriteUseCase(
    IEntityRepository<Asset> assetRepository,
    IEntityRepository<Sprite> spriteRepository
) {
    public async Task Handle(Guid id, UpsertSpriteRequest request, CancellationToken ct)
    {
        var spriteSheet = await assetRepository.GetByIdAsync(request.SpriteSheetId);
        if (spriteSheet == null)
        {
            throw new EntityNotFoundException("Sprite sheet does not exist");
        }
        
        var existingSprite = await spriteRepository.GetByIdAsync(id);
        if (existingSprite == null)
        {
            throw new EntityNotFoundException("Sprite does not exist");
        }
        
        existingSprite.Name  = request.Name;
        existingSprite.SpriteSheetId = request.SpriteSheetId;
        existingSprite.VerticallyAligned = request.VerticallyAligned;
        existingSprite.HasCollision =  request.HasCollision;
        existingSprite.BlockedAreaX  = request.BlockedAreaX;
        existingSprite.BlockedAreaY  = request.BlockedAreaY;
        existingSprite.BlockedAreaWidth  = request.BlockedAreaWidth;
        existingSprite.BlockedAreaHeight  = request.BlockedAreaHeight;
        
        spriteRepository.Update(existingSprite);
        await spriteRepository.SaveChangesAsync(ct);
    }
}