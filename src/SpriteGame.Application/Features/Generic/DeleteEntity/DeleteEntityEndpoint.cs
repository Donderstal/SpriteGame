using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace SpriteGame.Application.Features.Generic.DeleteEntity;

public static class DeleteEntityEndpoint
{
    public static RouteGroupBuilder MapDeleteEndpoint<TUseCase>(this RouteGroupBuilder endpointGroupBuilder)
        where TUseCase : IDeleteEntityUseCase
    {
        endpointGroupBuilder.MapDelete("/{id}", HandleRequest<TUseCase>);
        return endpointGroupBuilder;
    }
    
    private static async Task<IResult> HandleRequest<TUseCase>([FromRoute] Guid id, TUseCase useCase, CancellationToken ct)
        where TUseCase : IDeleteEntityUseCase
    {
        var deletedFile = await useCase.Handle(id, ct);
        
        return deletedFile 
            ? Results.NoContent()
            : Results.NotFound();
    }
}