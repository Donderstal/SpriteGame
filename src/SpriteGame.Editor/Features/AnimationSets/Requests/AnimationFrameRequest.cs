using System.ComponentModel.DataAnnotations;

namespace Editor.Features.AnimationSets.Requests;

public record AnimationFrameRequest(
    [Required] int X,
    [Required] int Y,
    [Required] int Width,
    [Required] int Height    
);