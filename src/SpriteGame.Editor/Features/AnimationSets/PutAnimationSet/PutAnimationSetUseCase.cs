using Microsoft.EntityFrameworkCore;
using Editor.Features.AnimationSets.Requests;
using Editor.Mappers;
using SpriteGame.Domain.Entities.Animations;
using SpriteGame.Persistence.Exceptions;
using SpriteGame.Persistence.Repositories;

namespace Editor.Features.AnimationSets.PutAnimationSet;

public class PutAnimationSetUseCase(
  IEntityRepository<AnimationSet> animationSetRepository,
  IEntityRepository<Animation> animationRepository
) {
    public async Task Handle(Guid animationSetId, AnimationSetRequest request, CancellationToken ct)
    {
        var existingAnimationSet = await animationSetRepository.GetByIdAsync(animationSetId);
        if (existingAnimationSet is null)
        {
            throw new EntityNotFoundException("AnimationSet does not exist");
        }
        
        var existingAnimations = await animationRepository.GetByExpressionAsync(
            animation => animation.AnimationSetId == animationSetId,
            query => query.Include(animation => animation.Frames)
        );
        
        animationRepository.DeleteRange(existingAnimations);
        
        existingAnimationSet.Name = request.Name;
        existingAnimationSet.Animations = [.. request.Animations.Select(animation => animation.ToEntity())];
        
        animationSetRepository.Update(existingAnimationSet);
        await animationSetRepository.SaveChangesAsync(ct);
    }
}
