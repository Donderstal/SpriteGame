using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using SpriteGame.Application.Responses;

namespace SpriteGame.Application.Features.Generic.GetEntity;

public static class GetEntityEndpoint
{
    public static RouteGroupBuilder MapGetEndpoint<TUseCase, TDto>(this RouteGroupBuilder endpointGroupBuilder, string name) 
        where TUseCase : IGetEntityUseCase<TDto>
    {
        endpointGroupBuilder.MapGet("/{id}", HandleRequest<TUseCase, TDto>).WithName(name);
        return endpointGroupBuilder;
    }
    
    private static async Task<IResult> HandleRequest<TUseCase, TDto>([FromRoute] Guid id, TUseCase useCase, CancellationToken ct) 
        where TUseCase : IGetEntityUseCase<TDto>
    {
        var dto = await useCase.Handle(id, ct);
        
        return dto == null 
            ? Results.NotFound() 
            : Results.Ok(new GetEntityResponse<TDto>(dto));
    }
}