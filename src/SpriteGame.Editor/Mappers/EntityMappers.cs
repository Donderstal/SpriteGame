using Editor.Features.Sprites;
using SpriteGame.Domain.Entities.Sprites;

namespace Editor.Mappers;

public static class EntityMappers
{
    public static Sprite ToSprite(this UpsertSpriteRequest request)
        => new()
        {
            SpriteSheetId = request.SpriteSheetId,
         
            Name = request.Name,
            HasCollision = request.HasCollision,
            VerticallyAligned = request.VerticallyAligned,
            
            BlockedAreaX = request.BlockedAreaX,
            BlockedAreaY = request.BlockedAreaY,
            BlockedAreaWidth = request.BlockedAreaWidth,
            BlockedAreaHeight = request.BlockedAreaHeight
        };
}