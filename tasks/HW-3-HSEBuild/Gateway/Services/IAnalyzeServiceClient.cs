using Gateway.Models;
namespace Gateway.Services;
public interface IAnalyzeServiceClient
{
    Task<BuildReportResponse> AnalyzeAsync(
        int submissionId,
        string fileId,
        string fileName,
        long sizeBytes,
        CancellationToken cancellationToken);
}