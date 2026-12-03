namespace SpriteGame.Application.Features.Generic.GetEntity;

public interface IGetEntityUseCase<TDto>
{
    Task<TDto?> Handle(Guid animationSetId, CancellationToken cancellationToken);
}