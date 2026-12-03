using System.ComponentModel.DataAnnotations;

namespace Editor.Features.AnimationSets.Requests;

public record AnimationSetRequest(
    [Required] string Name,
    List<AnimationRequest> Animations
);