using Azure.Messaging.ServiceBus;
using NexusManagementSystem.Services;

namespace NexusManagementSystem.Services;

public class ServiceBusMessagePublisher(
    IServiceProvider serviceProvider,
    IConfiguration configuration) : IMessagePublisher
{
    public async Task PublishAsync(
        string message,
        CancellationToken cancellationToken)
    {
        var client =
            serviceProvider.GetService<ServiceBusClient>();

        if (client is null)
        {
            throw new InvalidOperationException(
                "Azure Service Bus is not configured.");
        }

        var queueName =
            configuration["Azure:ServiceBus:QueueName"]
            ?? "nexus-events";

        await using var sender =
            client.CreateSender(queueName);

        await sender.SendMessageAsync(
            new ServiceBusMessage(message),
            cancellationToken);
    }
}