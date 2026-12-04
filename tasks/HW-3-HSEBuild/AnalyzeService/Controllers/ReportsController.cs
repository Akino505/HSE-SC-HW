using AnalyzeService.Data;
using AnalyzeService.Models;
using AnalyzeService.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AnalyzeService.Controllers;
[ApiController]
[Route("reports")]
public class ReportsController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly FileAnalysisService _analysisService;
    public ReportsController(
        AppDbContext db,
        FileAnalysisService analysisService)
    {
        _db = db;
        _analysisService = analysisService;
    }
    [HttpPost]
    public async Task<IActionResult> CreateReport([FromBody] CreateReportRequest request, CancellationToken cancellationToken)
    {
        var report = _analysisService.Analyze(
            request.SubmissionId,
            request.FileId,
            request.FileName,
            request.SizeBytes);

        _db.BuildReports.Add(report);
        await _db.SaveChangesAsync(cancellationToken);
        return Ok(report);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetReport(int id, CancellationToken cancellationToken)
    {
        var report = await _db.BuildReports
            .AsNoTracking()
            .FirstOrDefaultAsync(
                r => r.Id == id,
                cancellationToken);
        if (report == null)
        {
            return NotFound();
        }
        return Ok(report);
    }

    [HttpGet("by-submission/{submissionId}")]
    public async Task<IActionResult> GetReportBySubmission(int submissionId, CancellationToken cancellationToken)
    {
        var report = await _db.BuildReports.AsNoTracking()
            .FirstOrDefaultAsync(
                r => r.SubmissionId == submissionId,
                cancellationToken);

        if (report == null)
        {
            return NotFound();
        }
        return Ok(report);
    }
}

public class CreateReportRequest
{
    public int SubmissionId { get; set; }
    public string FileId { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public long SizeBytes { get; set; }
}