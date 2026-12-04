using AnalyzeService.Models;
namespace AnalyzeService.Services;
public class FileAnalysisService
{
    public BuildReport Analyze(
        int submissionId,
        string fileId,
        string fileName,
        long sizeBytes)
    {
        var report = new BuildReport(0, submissionId);
        report.FileId = fileId;
        report.FileName = fileName;
        report.SizeBytes = sizeBytes;
        if (string.IsNullOrWhiteSpace(fileName))
        {
            report.Details.Add("File name is empty.");
        }
        if (sizeBytes <= 0)
        {
            report.Details.Add("File is empty.");
        }
        report.Success = report.Details.Count == 0;
        report.Status = report.Success
            ? BuildStatus.Success
            : BuildStatus.Failed;
        return report;
    }
}