namespace SpriteGame.Application.Dtos;

public record AnimationSetDto(
    Guid Id,
    
    string Name,    
    List<AnimationDto> Animations
);