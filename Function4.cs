using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace Nexus.Functions;

public class QueueTriggerFunction(
    ILogger<QueueTriggerFunction> logger)
{
    [Function("NexusQueueProcessor")]
    public void Run(
        [ServiceBusTrigger(
            "%ServiceBusQueueName%",
            Connection = "ServiceBusConnection")]
        string message)
    {
        logger.LogInformation(
            "Nexus queue message received at {Utc}; payload length {Length}",
            DateTime.UtcNow,
            message.Length);

    }
}