using Editor.Features.Assets;
using Editor.Features.Sprites;

namespace Editor.Features;

internal static class UseCaseServiceCollectionExtensions
{
    public static IServiceCollection AddUseCases(this IServiceCollection services)
    {
        services.AddAssetUseCases()
            .AddSpriteUseCases();
        
        return services;
    }
}