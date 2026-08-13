namespace AssignmentSubmissionSystem.Application.Common.Interfaces;

public interface IFileStorageService
{
    /// <summary>Saves a file stream to storage and returns (storedPath, storedFileName).</summary>
    Task<(string StoredPath, string StoredFileName)> SaveAsync(
        Stream fileStream, string originalFileName, CancellationToken cancellationToken = default);

    Task<Stream> OpenReadAsync(string storedPath, CancellationToken cancellationToken = default);
}
