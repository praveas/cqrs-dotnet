// What type of projection handler am I implementing here?
// I am implementing a projection handler that listens to OrderCreatedEvent events.
// This handler will update the read database to reflect the new order that has been created.
// This is part of the CQRS pattern where we separate read and write models.
// The read database is optimized for queries and can be a different database or schema.
// In this case, we will assume that the read database is a separate SQLite database.
// The handler will implement the IEventHandler<OrderCreatedEvent> interface.

using MediatR;
using Microsoft.EntityFrameworkCore;
using SQLitePCL;

public class OrderCreatedProjectionHandler : INotificationHandler<OrderCreatedEvent>// IEventHandler<OrderCreatedEvent>
{
    private readonly ReadDbContext _context;

    public OrderCreatedProjectionHandler(ReadDbContext context)
    {
        _context = context;
    }
    // public async Task HandleAsync(OrderCreatedEvent evnt)
    public async Task Handle(OrderCreatedEvent notification, CancellationToken cancellationToken)
    {
        var order = new Order
        {
            Id = notification.OrderId,
            FirstName = notification.FirstName,
            LastName = notification.LastName,
            Status = "Created", // Default status for new orders
            CreatedAt = DateTime.Now, // Assuming the event does not carry this info
            TotalCost = notification.TotalCost
        };

        await _context.Orders.AddAsync(order, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }
}