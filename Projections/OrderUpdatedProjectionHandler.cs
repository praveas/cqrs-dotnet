using MediatR;
using Microsoft.EntityFrameworkCore;

public class OrderUpdatedProjectionHandler : INotificationHandler<OrderUpdatedEvent>
{
    private readonly ReadDbContext _readContext;

    public OrderUpdatedProjectionHandler(ReadDbContext readContext)
    {
        _readContext = readContext;
    }

    public async Task Handle(OrderUpdatedEvent notification, CancellationToken cancellationToken)
    {
        // Find the existing order in the read database
        var existingOrder = await _readContext.Orders
            .FirstOrDefaultAsync(o => o.Id == notification.OrderId, cancellationToken);

        if (existingOrder != null)
        {
            // Update the order in the read database
            existingOrder.FirstName = notification.FirstName;
            existingOrder.LastName = notification.LastName;
            existingOrder.Status = notification.NewStatus;
            existingOrder.TotalCost = notification.TotalCost;

            await _readContext.SaveChangesAsync(cancellationToken);
        }
        else
        {
            // If the order doesn't exist in read DB, create it
            // This handles edge cases where the read DB might be out of sync
            var newOrder = new Order
            {
                Id = notification.OrderId,
                FirstName = notification.FirstName,
                LastName = notification.LastName,
                Status = notification.NewStatus,
                TotalCost = notification.TotalCost,
                CreatedAt = notification.UpdatedAt
            };

            await _readContext.Orders.AddAsync(newOrder, cancellationToken);
            await _readContext.SaveChangesAsync(cancellationToken);
        }
    }
}
