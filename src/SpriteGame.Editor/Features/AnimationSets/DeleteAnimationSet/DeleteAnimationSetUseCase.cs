using SpriteGame.Application.Features.Generic.DeleteEntity;
using SpriteGame.Domain.Entities.Animations;
using SpriteGame.Persistence.Repositories;

namespace Editor.Features.AnimationSets.DeleteAnimationSet;

public class DeleteAnimationSetUseCase(
    IEntityRepository<AnimationSet> animationSetRepository    
) : IDeleteEntityUseCase
{
    public async Task<bool> Handle(Guid animationSetId, CancellationToken ct)
    {
        var spriteEntity = await animationSetRepository.GetByIdAsync(animationSetId);
        if (spriteEntity == null)
        {
            await Console.Error.WriteLineAsync($"Animationset entity with id {animationSetId} not found.");
            return false;
        }
        
        animationSetRepository.Delete(spriteEntity);
        await animationSetRepository.SaveChangesAsync(ct);
        return true;
    }
}