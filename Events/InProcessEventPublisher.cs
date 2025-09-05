// What does IServiceProvider do?
// IServiceProvider is an interface that defines a mechanism for retrieving service objects.
// In the context of dependency injection, it allows for the resolution of services at runtime.
// It will look for IEventHandler<TEvent> implementations and invoke their HandleAsync method.
public class InProcessEventPublisher : IEventPublisher
{
    private readonly IServiceProvider _serviceProvider;

    public InProcessEventPublisher(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    // How does PublishAsync work?
    // This method creates a new scope for resolving services.
    // It retrieves all registered event handlers for the given event type TEvent.
    // It then iterates over each handler and calls its HandleAsync method, passing the event.
    // This ensures that all relevant handlers process the event.
    // The use of a scope ensures that any scoped services used by the handlers are properly managed.
    // This is particularly important in web applications where services may have different lifetimes.
    // The method is asynchronous to allow for non-blocking operations, especially if handlers perform I/O-bound work.
    // This design promotes loose coupling and adheres to the Dependency Inversion Principle.
    // It allows for easy addition of new event handlers without modifying the publisher.
    // It also supports the Open/Closed Principle, as new functionality can be added by creating new handlers.
    // Overall, this implementation facilitates an event-driven architecture within the application.
    public async Task PublishAsync<TEvent>(TEvent evnt)
    {
        using (var scope = _serviceProvider.CreateScope())
        {
            var handlers = scope.ServiceProvider.GetServices<IEventHandler<TEvent>>();

            foreach (var handler in handlers)
            {
                await handler.HandleAsync(evnt);
            }
        }
    }
}