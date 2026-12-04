
using Gateway.Services;
using Microsoft.AspNetCore.Mvc;

namespace Gateway.Controllers;

[ApiController]
[Route("submissions")]
public class SubmissionsController : ControllerBase
{
    private readonly IStoreServiceClient _storeServiceClient;
    public SubmissionsController(
        IStoreServiceClient storeServiceClient)
    {
        _storeServiceClient = storeServiceClient;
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
            var storedFile = await _storeServiceClient.UploadAsync(
                file,
                cancellationToken
            );
            return Ok(new
            {
                studentName,
                assignmentId,
                fileId = storedFile.Id,
                fileName = storedFile.FileName,
                sizeBytes = storedFile.SizeBytes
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
