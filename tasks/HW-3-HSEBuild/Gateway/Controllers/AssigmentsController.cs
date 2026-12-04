using Gateway.Data;
using Gateway.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace Gateway.Controllers;

[ApiController]
[Route("assignments")]
public class AssignmentsController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IAnalyzeServiceClient _analyzeServiceClient;
    public AssignmentsController(AppDbContext db, IAnalyzeServiceClient analyzeServiceClient)
    {
        _db = db;
        _analyzeServiceClient = analyzeServiceClient;
    }

    [HttpGet("{assignmentId}/reports")]
    public async Task<IActionResult> GetAssignmentReports(
    string assignmentId,
    CancellationToken cancellationToken)
    {
        var submissions = await _db.Submissions
            .AsNoTracking()
            .Where(s => s.AssignmentId == assignmentId)
            .ToListAsync(cancellationToken);
        var results = new List<object>();
        foreach (var submission in submissions)
        {
            var report = await _analyzeServiceClient.GetReportBySubmissionAsync(submission.Id, cancellationToken);
            results.Add(new
            {
                submissionId = submission.Id,
                studentName = submission.StudentName,
                assignmentId = submission.AssignmentId,
                submittedAt = submission.SubmittedAt,
                fileId = submission.FileId,
                report
            });
        }
        return Ok(new
        {
            assignmentId,
            totalSubmissions = results.Count,
            reports = results
        });
    }
}