using Editor.Features.Sprites.DeleteSprite;
using Editor.Features.Sprites.PostSprite;
using Editor.Features.Sprites.PutSprite;

namespace Editor.Features.Sprites;

internal static class SpriteUseCaseServiceCollectionExtensions
{
    public static IServiceCollection AddSpriteUseCases(this IServiceCollection services)
    {
        services.AddScoped<DeleteSpriteUseCase>()
            .AddScoped<PostSpriteUseCase>()
            .AddScoped<PutSpriteUseCase>();
        
        return services;
    }
}