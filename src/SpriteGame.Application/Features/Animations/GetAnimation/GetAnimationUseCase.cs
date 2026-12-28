using Microsoft.EntityFrameworkCore;
using SpriteGame.Application.Dtos;
using SpriteGame.Application.Mappers;
using SpriteGame.Domain.Entities.Animations;
using SpriteGame.Persistence.Repositories;

namespace SpriteGame.Application.Features.Animations.GetAnimation;

public class GetAnimationUseCase(
    IEntityRepository<Animation> animationRepository
) {
    public async Task<AnimationDto?> Handle(Guid animationId, CancellationToken ct)
    {
        var animationEntity = await animationRepository.GetByIdAsync(
            animationId, 
            query => query.Include(animation => animation.Frames)
        );

        if (animationEntity is null)
        {
            await Console.Error.WriteLineAsync($"Animation entity with id {animationEntity} not found.");
            return null;
        }

        return animationEntity.ToAnimationDto();
    }
}
