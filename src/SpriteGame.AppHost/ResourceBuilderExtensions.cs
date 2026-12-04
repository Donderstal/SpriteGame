using SpriteGame.Domain.Constants;

namespace SpriteGame.AppHost;

public static class ResourceBuilderExtensions
{
    public static IResourceBuilder<ContainerResource> AddApiResources(this IResourceBuilder<ContainerResource> builder,
        IResourceBuilder<PostgresDatabaseResource> database,
        IResourceBuilder<RedisResource> cache)
    {
        builder.WithReference(database)
            .WithReference(cache)
            .WaitFor(database)
            .WithExternalHttpEndpoints()
            .WithVolume(
                FileStorageConstants.VolumeName,
                FileStorageConstants.StorageRootPath,
                env: FileStorageConstants.StorageRootPathEnvVar
            );
        
        return builder;
    }
}