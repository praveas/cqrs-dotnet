using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

public class UpdateOrderCommandHandler : IRequestHandler<UpdateOrderCommand, OrderDto?>
{
    private readonly WriteDbContext _writeContext;
    private readonly IValidator<UpdateOrderCommand> _validator;
    private readonly IMediator _mediator;

    public UpdateOrderCommandHandler(
        WriteDbContext writeContext,
        IValidator<UpdateOrderCommand> validator,
        IMediator mediator)
    {
        _writeContext = writeContext;
        _validator = validator;
        _mediator = mediator;
    }

    public async Task<OrderDto?> Handle(UpdateOrderCommand request, CancellationToken cancellationToken)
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
            return null; // Order not found
        }

        // Store the old status for event publishing
        var oldStatus = existingOrder.Status;

        // Update the order properties
        existingOrder.FirstName = request.FirstName;
        existingOrder.LastName = request.LastName;
        existingOrder.Status = request.Status;
        existingOrder.TotalCost = request.TotalCost;

        // Save changes to write database
        await _writeContext.SaveChangesAsync(cancellationToken);

        // Publish domain event for read database synchronization
        var orderUpdatedEvent = new OrderUpdatedEvent(
            existingOrder.Id,
            existingOrder.FirstName,
            existingOrder.LastName,
            existingOrder.Status,
            existingOrder.TotalCost,
            oldStatus,
            DateTime.UtcNow
        );

        await _mediator.Publish(orderUpdatedEvent, cancellationToken);

        // Return the updated order as DTO
        return new OrderDto(
            existingOrder.Id,
            existingOrder.FirstName,
            existingOrder.LastName,
            existingOrder.Status,
            existingOrder.CreatedAt,
            existingOrder.TotalCost
        );
    }
}
