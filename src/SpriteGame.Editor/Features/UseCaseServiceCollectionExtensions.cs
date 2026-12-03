using Editor.Features.AnimationSets;
using Editor.Features.Assets;
using Editor.Features.Sprites;

namespace Editor.Features;

internal static class UseCaseServiceCollectionExtensions
{
    public static IServiceCollection AddUseCases(this IServiceCollection services)
    {
        services.AddAnimationSetUseCases()
            .AddAssetUseCases()
            .AddSpriteUseCases();
        
        return services;
    }
}