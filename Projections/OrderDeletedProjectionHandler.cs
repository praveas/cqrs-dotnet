using MediatR;
using Microsoft.EntityFrameworkCore;

public class OrderDeletedProjectionHandler : INotificationHandler<OrderDeletedEvent>
{
    private readonly ReadDbContext _readContext;

    public OrderDeletedProjectionHandler(ReadDbContext readContext)
    {
        _readContext = readContext;
    }

    public async Task Handle(OrderDeletedEvent notification, CancellationToken cancellationToken)
    {
        // Find the existing order in the read database
        var existingOrder = await _readContext.Orders
            .FirstOrDefaultAsync(o => o.Id == notification.OrderId, cancellationToken);

        if (existingOrder != null)
        {
            // Remove the order from the read database
            _readContext.Orders.Remove(existingOrder);
            await _readContext.SaveChangesAsync(cancellationToken);
        }
        
        // Note: If the order doesn't exist in read DB, that's okay - it might have already been deleted
        // or the read DB might be slightly out of sync, which is acceptable in eventual consistency
    }
}
