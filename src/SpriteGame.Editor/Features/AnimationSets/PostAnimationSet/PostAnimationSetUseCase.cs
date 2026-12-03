using Editor.Features.AnimationSets.Requests;
using Editor.Mappers;
using SpriteGame.Domain.Entities.Animations;
using SpriteGame.Persistence.Repositories;

namespace Editor.Features.AnimationSets.PostAnimationSet;

public class PostAnimationSetUseCase(
  IEntityRepository<AnimationSet> animationSetRepository
) {
    public async Task<Guid> Handle(AnimationSetRequest request, CancellationToken ct)
    {
        var animationSetGuid = animationSetRepository.Add(request.ToEntity());
        await animationSetRepository.SaveChangesAsync(ct);
        
        return animationSetGuid;
    }
}