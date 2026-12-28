using Microsoft.EntityFrameworkCore;
using SpriteGame.Application.Dtos;
using SpriteGame.Application.Features.Generic.GetEntity;
using SpriteGame.Application.Mappers;
using SpriteGame.Domain.Entities.Animations;
using SpriteGame.Persistence.Repositories;

namespace SpriteGame.Application.Features.AnimationSets.GetAnimationSet;

public class GetAnimationSetUseCase(
    IEntityRepository<AnimationSet> animationSetRepository
) : IGetEntityUseCase<AnimationSetDto>
{
    public async Task<AnimationSetDto?> Handle(Guid id, CancellationToken cancellationToken)
    {
        var animationSetEntity = await animationSetRepository.GetByIdAsync(
            id,
            query => query.Include(set => set.Animations).ThenInclude(animation => animation.Frames)
        );
        
        if (animationSetEntity is null)
        {
            await Console.Error.WriteLineAsync($"AnimationSet entity with id {id} not found.");
            return null;
        }

        return animationSetEntity.ToAnimationSetDto();
    }
}
