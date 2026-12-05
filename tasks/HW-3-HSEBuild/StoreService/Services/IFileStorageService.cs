using StoreService.Models;
namespace StoreService.Services;

public interface IFileStorageService
{
    Task<Artifact> SaveAsync(
        IFormFile file,
        CancellationToken cancellationToken);
    Artifact? Get(string id);
}