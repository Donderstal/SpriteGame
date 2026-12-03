using System.ComponentModel.DataAnnotations;
using SpriteGame.Domain.Enums;

namespace Editor.Features.AnimationSets.Requests;

public record AnimationRequest(
    [Required] string Name,
    
    [Required] AnimationType Type,
    [Required] Direction Direction,
    
    List<AnimationFrameRequest> Frames 
);