namespace SpriteGame.Application.Responses;

public record GetEntityResponse<T>(
    T Entity    
);