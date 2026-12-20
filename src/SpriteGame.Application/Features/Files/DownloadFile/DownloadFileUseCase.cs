using SpriteGame.Application.Services;
using SpriteGame.Domain.Entities.Assets;
using SpriteGame.Persistence.Repositories;

namespace SpriteGame.Application.Features.Files.DownloadFile;

public class DownloadFileUseCase(
    FileStorageService fileStorageService,
    IEntityRepository<Asset> assetRepository 
) {
    public async Task<Asset?> Handle(Guid id, CancellationToken ct)
    {
        var assetEntity = await assetRepository.GetByIdAsync(id);
        
        if (assetEntity == null)
        {
            await Console.Error.WriteLineAsync($"Asset entity with id {id} not found.");
            return null;
        }
        
        fileStorageService.ValidateFileExists(assetEntity.Path);
        return assetEntity;
    }
}