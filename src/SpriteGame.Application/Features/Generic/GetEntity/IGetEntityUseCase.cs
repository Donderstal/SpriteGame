namespace SpriteGame.Application.Features.Generic.GetEntity;

public interface IGetEntityUseCase<TDto>
{
    Task<TDto?> Handle(Guid id, CancellationToken cancellationToken);
}