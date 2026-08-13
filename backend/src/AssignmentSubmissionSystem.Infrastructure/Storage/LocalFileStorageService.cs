using AssignmentSubmissionSystem.Application.Common.Interfaces;
using Microsoft.Extensions.Configuration;

namespace AssignmentSubmissionSystem.Infrastructure.Storage;

/// <summary>
/// Stores submitted files on local disk under Storage:UploadsPath (default "uploads",
/// relative to the process's working directory — i.e. the Api project when run via
/// `dotnet run`). Each file is prefixed with a GUID to avoid name collisions.
/// A cloud provider (e.g. Azure Blob Storage) could implement the same interface
/// later without any controller changes.
/// </summary>
public class LocalFileStorageService : IFileStorageService
{
    private readonly string _rootPath;

    public LocalFileStorageService(IConfiguration configuration)
    {
        _rootPath = configuration["Storage:UploadsPath"] ?? "uploads";
        Directory.CreateDirectory(_rootPath);
    }

    public async Task<(string StoredPath, string StoredFileName)> SaveAsync(
        Stream fileStream, string originalFileName, CancellationToken cancellationToken = default)
    {
        var safeExtension = Path.GetExtension(originalFileName);
        var storedFileName = $"{Guid.NewGuid()}{safeExtension}";
        var storedPath = Path.Combine(_rootPath, storedFileName);

        await using var output = File.Create(storedPath);
        await fileStream.CopyToAsync(output, cancellationToken);

        return (storedPath, storedFileName);
    }

    public Task<Stream> OpenReadAsync(string storedPath, CancellationToken cancellationToken = default)
    {
        Stream stream = File.OpenRead(storedPath);
        return Task.FromResult(stream);
    }
}
