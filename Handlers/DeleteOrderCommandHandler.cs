using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

public class DeleteOrderCommandHandler : IRequestHandler<DeleteOrderCommand, bool>
{
    private readonly WriteDbContext _writeContext;
    private readonly IValidator<DeleteOrderCommand> _validator;
    private readonly IMediator _mediator;

    public DeleteOrderCommandHandler(
        WriteDbContext writeContext,
        IValidator<DeleteOrderCommand> validator,
        IMediator mediator)
    {
        _writeContext = writeContext;
        _validator = validator;
        _mediator = mediator;
    }

    public async Task<bool> Handle(DeleteOrderCommand request, CancellationToken cancellationToken)
    {
        // Validate the command
        var validationResult = await _validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }

        // Find the existing order
        var existingOrder = await _writeContext.Orders
            .FirstOrDefaultAsync(o => o.Id == request.Id, cancellationToken);

        if (existingOrder == null)
        {
            return false; // Order not found
        }

        // Store order details before deletion for the event
        var orderDetails = new
        {
            existingOrder.Id,
            existingOrder.FirstName,
            existingOrder.LastName,
            existingOrder.Status,
            existingOrder.TotalCost
        };

        // Remove the order from write database
        _writeContext.Orders.Remove(existingOrder);
        await _writeContext.SaveChangesAsync(cancellationToken);

        // Publish domain event for read database synchronization
        var orderDeletedEvent = new OrderDeletedEvent(
            orderDetails.Id,
            orderDetails.FirstName,
            orderDetails.LastName,
            orderDetails.Status,
            orderDetails.TotalCost,
            DateTime.UtcNow
        );

        await _mediator.Publish(orderDeletedEvent, cancellationToken);

        return true; // Successfully deleted
    }
}
