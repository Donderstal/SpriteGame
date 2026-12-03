using SpriteGame.Domain.Enums;

namespace SpriteGame.Domain.Entities.Animations;

public class Animation : IEntity
{
    public Guid Id { get; set; }
    
    public Guid AnimationSetId { get; set; }
    public AnimationSet AnimationSet { get; set; } = null!;
    
    public required string Name { get; set; }
    public AnimationType Type { get; set; }
    public Direction Direction { get; set; }

    public ICollection<AnimationFrame> Frames { get; set; } = new List<AnimationFrame>();
}