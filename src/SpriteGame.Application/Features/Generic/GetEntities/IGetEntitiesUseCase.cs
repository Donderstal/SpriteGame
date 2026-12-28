namespace SpriteGame.Application.Features.Generic.GetEntities;

public interface IGetEntitiesUseCase<TDtoList>
{
    Task<TDtoList> Handle(Guid id, CancellationToken cancellationToken);
}