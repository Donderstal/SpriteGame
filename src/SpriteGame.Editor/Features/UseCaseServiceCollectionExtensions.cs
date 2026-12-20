using Editor.Features.AnimationSets;
using Editor.Features.Assets;
using Editor.Features.Sprites;
using SpriteGame.Application.Features.Files;

namespace Editor.Features;

internal static class UseCaseServiceCollectionExtensions
{
    public static IServiceCollection AddUseCases(this IServiceCollection services)
    {
        services.AddAnimationSetUseCases()
            .AddAssetUseCases()
            .AddFileUseCases()
            .AddSpriteUseCases();
        
        return services;
    }
}