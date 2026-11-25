using System.ComponentModel.DataAnnotations;
using SpriteGame.Domain.Enums;

namespace Editor.Features.Animations;

public record UpsertAnimationRequest
(
    [Required] Guid AnimationSetId,
    [Required] string Name,
    
    [Required] AnimationType Type,
    [Required] Direction Direction
);