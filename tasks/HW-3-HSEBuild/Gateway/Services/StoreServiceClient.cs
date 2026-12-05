using Gateway.Models;
namespace Gateway.Services;

public class StoreServiceClient : IStoreServiceClient
{
    private readonly HttpClient _httpClient;
    public StoreServiceClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }
    public async Task<StoreFileResponse> UploadAsync(
        IFormFile file,
        CancellationToken cancellationToken)
    {
        using var content = new MultipartFormDataContent();
        await using var fileStream = file.OpenReadStream();
        using var streamContent = new StreamContent(fileStream);
        content.Add(
            streamContent,
            "file",
            file.FileName
        );
        var response = await _httpClient.PostAsync(
            "/files",
            content,
            cancellationToken
        );
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<StoreFileResponse>(
            cancellationToken: cancellationToken
        );
        return result ?? throw new InvalidOperationException(
            "StoreService returned an empty response."
        );
    }
}
