using ClubEase.Application.Common.Exceptions;
using ClubEase.Application.Common.Interfaces;
using ClubEase.Application.Common.Settings;
using Microsoft.Extensions.Options;

namespace ClubEase.Infrastructure.Services;

/// <summary>
/// Stores uploaded files on the local filesystem under the web root and returns a public URL.
/// Validates extension and size to keep uploads secure.
/// </summary>
public class LocalFileStorage : IFileStorage
{
    private readonly FileStorageSettings _settings;

    public LocalFileStorage(IOptions<FileStorageSettings> settings) => _settings = settings.Value;

    public async Task<string> SaveAsync(FileUpload file, string folder, CancellationToken ct = default)
    {
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

        if (!_settings.AllowedExtensions.Contains(extension))
            throw new ConflictException($"File type '{extension}' is not allowed.");

        if (file.Length <= 0 || file.Length > _settings.MaxFileSizeBytes)
            throw new ConflictException("File size is invalid or exceeds the allowed limit.");

        var targetDir = Path.Combine(_settings.WebRootPath, "uploads", folder);
        Directory.CreateDirectory(targetDir);

        var safeName = $"{Guid.NewGuid():N}{extension}";
        var fullPath = Path.Combine(targetDir, safeName);

        await using (var stream = new FileStream(fullPath, FileMode.Create))
        {
            await file.Content.CopyToAsync(stream, ct);
        }

        return $"{_settings.PublicPath.TrimEnd('/')}/{folder}/{safeName}";
    }
}
