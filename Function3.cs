using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace Nexus.Functions.Functions;

public class BlobTriggerFunction(
    ILogger<BlobTriggerFunction> logger)
{
    [Function("NexusPhotoBlobProcessor")]
    public Task Run(
        [BlobTrigger(
            "%PhotosContainer%/{name}",
            Connection = "PhotosStorageConnection")]
        Stream blob,
        string name)
    {
        logger.LogInformation(
            "New photo blob detected: {Name}, {Length} bytes",
            name,
            blob.Length);


        return Task.CompletedTask;
    }
}