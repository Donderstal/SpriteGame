namespace SpriteGame.Domain.Entities.Animations;

public class AnimationSet : IEntity
{
    public Guid Id { get; set; }
    
    public required string Name  { get; set; }
    
    public ICollection<Animation> Animations { get; set; } = new List<Animation>();
}