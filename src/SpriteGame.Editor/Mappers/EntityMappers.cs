using Editor.Features.AnimationSets.Requests;
using Editor.Features.Sprites;
using SpriteGame.Domain.Entities.Animations;
using SpriteGame.Domain.Entities.Sprites;

namespace Editor.Mappers;

public static class EntityMappers
{
    public static Sprite ToEntity(this SpriteRequest request)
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

    public static AnimationSet ToEntity(this AnimationSetRequest request)
        => new()
        {
            Name = request.Name,
            Animations = [
                .. request.Animations.Select(animation => animation.ToEntity())
            ]
        };
    
    public static Animation ToEntity(this AnimationRequest request)
        => new()
        {
            Name = request.Name,
            Type = request.Type,
            Direction = request.Direction,
            Frames = [
                ..request.Frames.Select(frame => frame.ToEntity())
            ]
        };

    private static AnimationFrame ToEntity(this AnimationFrameRequest request)
        => new()
        {
            X =  request.X,
            Y =  request.Y,
            Width = request.Width,
            Height = request.Height
        };
}