
using Microsoft.AspNetCore.Mvc;
using StoreService.Services;

namespace StoreService.Controllers;

[ApiController]
[Route("files")]
public class FilesController : ControllerBase
{
    private readonly IFileStorageService _fileStorageService;
    public FilesController(IFileStorageService fileStorageService)
    {
        _fileStorageService = fileStorageService;
    }
    [HttpPost]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> Upload(
        IFormFile file,
        CancellationToken cancellationToken)
    {
        try
        {
            var artifact = await _fileStorageService.SaveAsync(
                file,
                cancellationToken
            );

            return Ok(new
            {
                artifact.Id,
                artifact.FileName,
                artifact.SizeBytes
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                error = ex.Message
            });
        }
    }

    [HttpGet("{id}")]
    public IActionResult Download(string id)
    {
        var artifact = _fileStorageService.Get(id);
        if (artifact == null)
        {
            return NotFound(new
            {
                error = "File not found."
            });
        }
        return PhysicalFile(
            artifact.StoragePath,
            "application/octet-stream",
            artifact.FileName
        );
    }
}
