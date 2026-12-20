using Microsoft.Extensions.DependencyInjection;
using SpriteGame.Application.Features.Files.DownloadFile;

namespace SpriteGame.Application.Features.Files;

public static class FileUseCaseServiceCollectionExtensions
{
    public static IServiceCollection AddFileUseCases(this IServiceCollection services)
    {
        services.AddScoped<DownloadFileUseCase>();
        
        return services;
    }
}