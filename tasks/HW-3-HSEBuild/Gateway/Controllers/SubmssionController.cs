using Gateway.Data;
using Gateway.Models;
using Gateway.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Gateway.Controllers;

[ApiController]
[Route("submissions")]
public class SubmissionsController : ControllerBase
{
    private readonly IAnalyzeServiceClient _analyzeServiceClient;
    private readonly IStoreServiceClient _storeServiceClient;
    private readonly AppDbContext _db;

    public SubmissionsController(
        IStoreServiceClient storeServiceClient, IAnalyzeServiceClient analyzeServiceClient, AppDbContext db)
    {
        _storeServiceClient = storeServiceClient;
        _analyzeServiceClient = analyzeServiceClient;
        _db = db;
    }
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var submissions = await _db.Submissions.AsNoTracking().ToListAsync(cancellationToken);
        return Ok(submissions);
    }
    [HttpPost]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> CreateSubmission([FromForm] string studentName, [FromForm] string assignmentId,
        IFormFile file, CancellationToken cancellationToken)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest(new
            {
                error = "File is empty."
            });
        }
        try
        {
            var storedFile = await _storeServiceClient.UploadAsync(file, cancellationToken);
            var submission = new Submission(studentName, assignmentId, storedFile.Id);
            _db.Submissions.Add(submission);
            await _db.SaveChangesAsync(cancellationToken);
            BuildReportResponse report;
            try
            {
                report = await _analyzeServiceClient.AnalyzeAsync(
                    submission.Id,
                    storedFile.Id,
                    storedFile.FileName,
                    storedFile.SizeBytes,
                    cancellationToken);
            }
            catch (HttpRequestException ex)
            {
                return StatusCode(502, new
                {
                    error = "AnalyzeService is unavailable.",
                    submissionId = submission.Id,
                    details = ex.Message
                });
            }

            return Ok(new
            {
                studentName,
                assignmentId,
                fileId = storedFile.Id,
                fileName = storedFile.FileName,
                sizeBytes = storedFile.SizeBytes,
                submissionId = submission.Id,
                submittedAt = submission.SubmittedAt,
                buildReport = report
            });
        }
        catch (HttpRequestException ex)
        {
            return StatusCode(502, new
            {
                error = "StoreService is unavailable.",
                details = ex.Message
            });
        }
        catch (TaskCanceledException)
        {
            return StatusCode(504, new
            {
                error = "A downstream service request timed out."
            });
        }
    }
}
