using Editor.Features.AnimationSets.DeleteAnimationSet;
using Editor.Features.AnimationSets.PostAnimationSet;
using Editor.Features.AnimationSets.PutAnimationSet;
using SpriteGame.Application.Features.AnimationSets.GetAnimationSet;

namespace Editor.Features.AnimationSets;

internal static class AnimationSetUseCaseServiceCollectionExtensions
{
    public static IServiceCollection AddAnimationSetUseCases(this IServiceCollection services)
    {
        services.AddScoped<DeleteAnimationSetUseCase>()
            .AddScoped<GetAnimationSetUseCase>()
            .AddScoped<PostAnimationSetUseCase>()
            .AddScoped<PutAnimationSetUseCase>();
        
        return services;
    }
}