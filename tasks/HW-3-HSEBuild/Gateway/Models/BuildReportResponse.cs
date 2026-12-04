namespace Gateway.Models;

public class BuildReportResponse
{
    public int Id { get; set; }
    public int SubmissionId { get; set; }
    public string FileId { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public long SizeBytes { get; set; }
    public int Status { get; set; }
    public bool Success { get; set; }
    public List<string> Details { get; set; } = new();
    public DateTime CreatedAt { get; set; }
}