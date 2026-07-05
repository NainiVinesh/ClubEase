namespace ClubEase.Application.Common.Interfaces;

public record FileUpload(string FileName, string ContentType, long Length, Stream Content);

/// <summary>Persists uploaded files (e.g. event posters) and returns a public relative URL.</summary>
public interface IFileStorage
{
    Task<string> SaveAsync(FileUpload file, string folder, CancellationToken ct = default);
}
