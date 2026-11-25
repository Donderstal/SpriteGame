using SpriteGame.Domain.Entities.Animations;
using SpriteGame.Persistence.Repositories;

namespace Editor.Features.Animations.PostAnimationEndpoint;

public class PostAnimationUseCase(
  IEntityRepository<Animation> animationRepository  
) {
    public async Task<Guid> Handle(UpsertAnimationRequest request, CancellationToken ct)
    {
        return new Guid();
    }
}