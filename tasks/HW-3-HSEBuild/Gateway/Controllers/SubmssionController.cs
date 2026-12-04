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
    private readonly IStoreServiceClient _storeServiceClient;
    private readonly AppDbContext _db;

    public SubmissionsController(
        IStoreServiceClient storeServiceClient, AppDbContext db)
    {
        _storeServiceClient = storeServiceClient;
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
    public async Task<IActionResult> CreateSubmission(
        [FromForm] string studentName,
        [FromForm] string assignmentId,
        IFormFile file,
        CancellationToken cancellationToken)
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
            var submission = new Submission(
                studentName,
                assignmentId,
                storedFile.Id);
            _db.Submissions.Add(submission);
            await _db.SaveChangesAsync(cancellationToken);
            return Ok(new
            {
                studentName,
                assignmentId,
                fileId = storedFile.Id,
                fileName = storedFile.FileName,
                sizeBytes = storedFile.SizeBytes,
                submissionId = submission.Id,
                submittedAt = submission.SubmittedAt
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
    }
}
