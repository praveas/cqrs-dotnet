// What am I doing here?
// This is a simple implementation of an event publisher that writes events to the console.
// In a real-world application, you might want to publish events to a message broker like 
// RabbitMQ, Kafka, etc.
public class ConsoleEventPublisher : IEventPublisher
{
    public Task PublishAsync<TEvent>(TEvent evnt)
    {
        Console.WriteLine($"--> Event Published: {evnt}");
        return Task.CompletedTask;
    }
}