using SpriteGame.Domain.Entities.Animations;

namespace SpriteGame.Domain.Entities.Sprites;

public class SpriteAnimationSets : IEntity
{
    public Guid Id { get; set; }
    
    public Guid SpriteId { get; set; }
    public Sprite Sprite { get; set; } = null!;
    
    public Guid AnimationSetId { get; set; }
    public AnimationSet AnimationSet { get; set; } = null!;
}