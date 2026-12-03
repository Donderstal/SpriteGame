using System.ComponentModel.DataAnnotations;

namespace Editor.Features.Sprites;

public record SpriteRequest(
    [Required] Guid SpriteSheetId, 
    
    [Required] string Name,
    [Required] bool HasCollision,
    [Required] bool VerticallyAligned,
    
    int? BlockedAreaX,
    int? BlockedAreaY,
    int? BlockedAreaWidth,
    int? BlockedAreaHeight
);