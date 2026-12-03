using SpriteGame.Application.Dtos;
using SpriteGame.Application.Features.Generic.GetEntity;
using SpriteGame.Application.Mappers;
using SpriteGame.Domain.Entities.Animations;
using SpriteGame.Persistence.Repositories;

namespace SpriteGame.Application.Features.AnimationSets.GetAnimationSet;

public class GetAnimationSetUseCase(
    IEntityRepository<AnimationSet>  animationSetRepository,
    IEntityRepository<Animation> animationRepository
) : IGetEntityUseCase<AnimationSetDto>
{
    public async Task<AnimationSetDto?> Handle(Guid animationSetId, CancellationToken cancellationToken)
    {
        var animationSetEntity = await animationSetRepository.GetByIdAsync(animationSetId);
        if (animationSetEntity == null)
        {
            await Console.Error.WriteLineAsync($"AnimationSet entity with id {animationSetId} not found.");
            return null;
        }

        animationSetEntity.Animations = await animationRepository.GetByExpressionAsync(
            animation => animation.AnimationSetId == animationSetId,
            animation => animation.Frames
        );

        return animationSetEntity.ToAnimationSetDto();
    }
}