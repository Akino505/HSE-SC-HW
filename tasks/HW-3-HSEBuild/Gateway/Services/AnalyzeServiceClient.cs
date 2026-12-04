using System.Net.Http.Json;
using Gateway.Models;
namespace Gateway.Services;

public class AnalyzeServiceClient : IAnalyzeServiceClient
{
    private readonly HttpClient _httpClient;
    public AnalyzeServiceClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }
    public async Task<BuildReportResponse> AnalyzeAsync(
        int submissionId,
        string fileId,
        string fileName,
        long sizeBytes,
        CancellationToken cancellationToken)
    {
        var request = new
        {
            submissionId,
            fileId,
            fileName,
            sizeBytes
        };
        var response = await _httpClient.PostAsJsonAsync(
            "/reports",
            request,
            cancellationToken);
        response.EnsureSuccessStatusCode();
        var report = await response.Content.ReadFromJsonAsync<BuildReportResponse>(
            cancellationToken: cancellationToken);
        if (report == null)
        {
            throw new HttpRequestException("AnalyzeService returned an empty response.");
        }
        return report;
    }
    public async Task<BuildReportResponse?> GetReportBySubmissionAsync(int submissionId, CancellationToken cancellationToken)
    {
        var response = await _httpClient.GetAsync($"/reports/by-submission/{submissionId}", cancellationToken);
        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return null;
        }
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<BuildReportResponse>(cancellationToken: cancellationToken);
    }
}