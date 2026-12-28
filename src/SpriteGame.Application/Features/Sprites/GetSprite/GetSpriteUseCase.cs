using Microsoft.EntityFrameworkCore;
using SpriteGame.Application.Dtos;
using SpriteGame.Application.Features.Generic.GetEntity;
using SpriteGame.Application.Mappers;
using SpriteGame.Application.Services;
using SpriteGame.Domain.Entities.Animations;
using SpriteGame.Domain.Entities.Sprites;
using SpriteGame.Persistence.Repositories;

namespace SpriteGame.Application.Features.Sprites.GetSprite;

public class GetSpriteUseCase(
    FileStorageService fileStorageService,
    IEntityRepository<Sprite> spriteRepository,
    IEntityRepository<Animation> animationRepository
) : IGetEntityUseCase<SpriteDto> {
    public async Task<SpriteDto?> Handle(Guid id, CancellationToken cancellationToken) 
    {
        var spriteEntity = await spriteRepository.GetByIdAsync(
            id, 
            query => query
                .Include(sprite => sprite.SpriteSheet)
                .Include(sprite => sprite.SpriteAnimations)
        );
        
        if (spriteEntity is null)
        {
            await Console.Error.WriteLineAsync($"Sprite entity with id {id} not found.");
            return null;
        }

        fileStorageService.ValidateFileExists(spriteEntity.SpriteSheet.Path);

        var animationIds = spriteEntity.SpriteAnimations.Select(spriteAnimation => spriteAnimation.Id);
        var animations = (
            await animationRepository.GetByExpressionAsync(animation => animationIds.Contains(animation.Id))
        ).Select(
            spriteAnimation => spriteAnimation.ToAnimationDto()
        ).ToList();

        return spriteEntity.ToSpriteDto(animations);
    }
}
