namespace ClubEase.Application.Common.Settings;

/// <summary>Configuration for local file storage of uploads (e.g. event posters).</summary>
public class FileStorageSettings
{
    public const string SectionName = "FileStorage";

    /// <summary>Absolute path to the web root used to serve static files.</summary>
    public string WebRootPath { get; set; } = string.Empty;

    /// <summary>Public URL segment mapped to the uploads directory.</summary>
    public string PublicPath { get; set; } = "/uploads";

    public long MaxFileSizeBytes { get; set; } = 5 * 1024 * 1024;

    public string[] AllowedExtensions { get; set; } = { ".jpg", ".jpeg", ".png", ".webp" };
}
