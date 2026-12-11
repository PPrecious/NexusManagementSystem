namespace NexusManagementSystem.Services;

public interface IPhotoStorage
{
    Task<string> UploadAsync(
        Stream stream,
        string fileName,
        string contentType,
        CancellationToken cancellationToken);
}