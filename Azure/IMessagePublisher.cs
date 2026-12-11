namespace NexusManagementSystem.Services;

public interface IMessagePublisher
{
    Task PublishAsync(
        string message,
        CancellationToken cancellationToken);
}