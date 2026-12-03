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
    public async Task<SpriteDto?> Handle(Guid animationSetId, CancellationToken cancellationToken) 
    {
        var spriteEntity = await spriteRepository.GetByIdAsync(
            animationSetId, 
            sprite => sprite.SpriteSheet,
            sprite => sprite.SpriteAnimations
        );
        
        if (spriteEntity == null)
        {
            await Console.Error.WriteLineAsync($"Sprite entity with id {animationSetId} not found.");
            return null;
        }

        var spriteSheetBase64 = await fileStorageService.GetFileAsBase64(spriteEntity.SpriteSheet.Path, cancellationToken);
        if (string.IsNullOrEmpty(spriteSheetBase64))
        {
            await Console.Error.WriteLineAsync($"File {spriteEntity.SpriteSheet.Id} not found at path {spriteEntity.SpriteSheet.Path}.");
            return null;
        }

        var animationIds = spriteEntity.SpriteAnimations.Select(spriteAnimation => spriteAnimation.Id);
        var animations = (
            await animationRepository.GetByExpressionAsync(animation => animationIds.Contains(animation.Id))
        ).Select(
            spriteAnimation => spriteAnimation.ToAnimationDto()
        ).ToList();

        return spriteEntity.ToSpriteDto(spriteSheetBase64, animations);
    }
}