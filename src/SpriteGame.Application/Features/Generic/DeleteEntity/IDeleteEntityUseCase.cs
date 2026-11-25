namespace SpriteGame.Application.Features.Generic.DeleteEntity;

public interface IDeleteEntityUseCase
{
    Task<bool> Handle(Guid id, CancellationToken cancellationToken);
}