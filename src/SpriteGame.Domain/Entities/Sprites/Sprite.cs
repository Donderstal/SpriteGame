using SpriteGame.Domain.Entities.Assets;

namespace SpriteGame.Domain.Entities.Sprites;

public class Sprite : IEntity
{
    public Guid Id { get; set; }
    
    public Guid SpriteSheetId { get; set; }
    public Asset SpriteSheet { get; set; } = null!;
    
    public required string Name { get; set; }
    public bool HasCollision { get; set; }
    public bool VerticallyAligned  { get; set; }
    
    public int? BlockedAreaX { get; set; }
    public int? BlockedAreaY { get; set; }
    public int? BlockedAreaWidth { get; set; }
    public int? BlockedAreaHeight { get; set; }

    public ICollection<SpriteAnimationSets> SpriteAnimations { get; } = new List<SpriteAnimationSets>();
}