namespace AnalyzeService.Models;

public class BuildReport
{
    public int Id { get; set; }
    public int SubmissionId { get; set; }
    public string FileId { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public long SizeBytes { get; set; }
    public BuildStatus Status { get; set; }
    public bool Success { get; set; }
    public List<string> Details { get; set; }
    public DateTime CreatedAt { get; set; }
    public BuildReport()
    {
        Details = new List<string>();
        CreatedAt = DateTime.Now;
    }
    public BuildReport(int id, int submissionId)
    {
        Id = id;
        SubmissionId = submissionId;
        Status = BuildStatus.Pending;
        Success = false;
        Details = new List<string>();
        CreatedAt = DateTime.Now;
    }
}
