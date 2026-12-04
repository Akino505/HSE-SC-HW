using Gateway.Models;

namespace Gateway.Services
{
    public interface IStoreServiceClient
    {
        Task<StoreFileResponse> UploadAsync(IFormFile file, CancellationToken cancellationToken);
    }
}
