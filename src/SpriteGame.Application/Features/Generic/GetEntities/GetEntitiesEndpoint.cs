using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace SpriteGame.Application.Features.Generic.GetEntities;

public static class GetEntitiesEndpoint
{
    public static RouteGroupBuilder MapGetAllEndpoint<TUseCase, TDtoList>(this RouteGroupBuilder endpointGroupBuilder) 
        where TUseCase : IGetEntitiesUseCase<TDtoList>
    {
        endpointGroupBuilder.MapGet("/", HandleRequest<TUseCase, TDtoList>);
        return endpointGroupBuilder;
    }
    
    private static async Task<IResult> HandleRequest<TUseCase, TDtoList>(TUseCase useCase, CancellationToken ct) 
        where TUseCase : IGetEntitiesUseCase<TDtoList>
    {
        var dto = await useCase.Handle(ct);
        
        return dto == null 
            ? Results.NotFound() 
            : Results.Ok(dto);
    }
}