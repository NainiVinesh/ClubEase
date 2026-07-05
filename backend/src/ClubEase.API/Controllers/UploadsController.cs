using ClubEase.API.Common;
using ClubEase.Application.Common.Exceptions;
using ClubEase.Application.Common.Interfaces;
using ClubEase.Application.Common.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClubEase.API.Controllers;

[ApiController]
[Route("api/uploads")]
[Produces("application/json")]
[Authorize(Roles = Roles.ClubStaff)]
public class UploadsController : ControllerBase
{
    private readonly IFileStorage _fileStorage;

    public UploadsController(IFileStorage fileStorage) => _fileStorage = fileStorage;

    /// <summary>Uploads an event poster image and returns its public URL.</summary>
    [HttpPost("poster")]
    [RequestSizeLimit(6 * 1024 * 1024)]
    public async Task<ActionResult<ApiResponse<string>>> UploadPoster(IFormFile file, CancellationToken ct)
    {
        if (file is null || file.Length == 0)
            throw new ConflictException("No file was uploaded.");

        await using var stream = file.OpenReadStream();
        var upload = new FileUpload(file.FileName, file.ContentType, file.Length, stream);
        var url = await _fileStorage.SaveAsync(upload, "posters", ct);

        return Ok(ApiResponse<string>.Ok(url, "File uploaded."));
    }
}
