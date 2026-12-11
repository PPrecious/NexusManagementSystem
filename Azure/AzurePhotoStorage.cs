using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using NexusManagementSystem.Services;

namespace NexusManagementSystem.Services;

public class AzurePhotoStorage(
    IServiceProvider serviceProvider,
    IConfiguration configuration) : IPhotoStorage
{
    public async Task<string> UploadAsync(
        Stream stream,
        string fileName,
        string contentType,
        CancellationToken cancellationToken)
    {
        var client = serviceProvider.GetService<BlobServiceClient>()
            ?? throw new InvalidOperationException(
                "Azure Blob Storage is not configured.");

        var containerName =
            configuration["Azure:Storage:PhotoContainer"]
            ?? "nexus-floor-photos";

        var container =
            client.GetBlobContainerClient(containerName);

        await container.CreateIfNotExistsAsync(
            PublicAccessType.None,
            cancellationToken: cancellationToken);

        var safeName = Path.GetFileName(fileName);
        var blobName = $"{Guid.NewGuid():N}-{safeName}";

        var blob = container.GetBlobClient(blobName);

        await blob.UploadAsync(
            stream,
            new BlobHttpHeaders
            {
                ContentType = contentType
            },
            cancellationToken: cancellationToken);

        return blobName;
    }
}