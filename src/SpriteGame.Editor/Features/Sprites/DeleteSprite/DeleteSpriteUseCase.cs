using SpriteGame.Application.Features.Generic.DeleteEntity;
using SpriteGame.Domain.Entities.Sprites;
using SpriteGame.Persistence.Repositories;

namespace Editor.Features.Sprites.DeleteSprite;

public class DeleteSpriteUseCase(
    IEntityRepository<Sprite> spriteRepository
) : IDeleteEntityUseCase {
    public async Task<bool> Handle(Guid spriteId, CancellationToken ct)
    {
        var spriteEntity = await spriteRepository.GetByIdAsync(spriteId);
        if (spriteEntity == null)
        {
            await Console.Error.WriteLineAsync($"Sprite entity with id {spriteId} not found.");
            return false;
        }
        
        spriteRepository.Delete(spriteEntity);
        await spriteRepository.SaveChangesAsync(ct);
        return true;
    }
}