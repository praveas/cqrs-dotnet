using FluentValidation;
using MediatR;

public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, OrderDto>
{
    private readonly WriteDbContext _context;
    private readonly IValidator<CreateOrderCommand> _validator;
    private readonly IMediator _mediator;

    // Injecting DbContext and Validator through constructor and event publisher
    public CreateOrderCommandHandler(
        WriteDbContext context,
        IValidator<CreateOrderCommand> validator,
        IMediator mediator)
    {
        _context = context;
        _validator = validator;
        _mediator = mediator;
    }

    public async Task<OrderDto> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        var validationResult = await _validator.ValidateAsync(request, cancellationToken);

        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }

        var order = new Order
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            Status = request.Status,
            TotalCost = request.TotalCost,
            CreatedAt = DateTime.Now
        };

        await _context.Orders.AddAsync(order, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        var orderCreatedEvent = new OrderCreatedEvent(
            order.Id,
            order.FirstName,
            order.LastName,
            order.TotalCost
        );

        // await _eventPublisher.PublishAsync(orderCreatedEvent);
        await _mediator.Publish(orderCreatedEvent);

        return new OrderDto(
            order.Id,
            order.FirstName,
            order.LastName,
            order.Status,
            order.CreatedAt,
            order.TotalCost
        );
    }

    // why not void? because we want to return the created order
    // why not nullable Order? because we are creating a new order here
    // why static? because we don't need to maintain any state in this handler
    // why async? because we are doing database operations which are I/O bound
    // public static async Task<Order> Handle(CreateOrderCommand command, AppDbContext context)
    // {
    //     var order = new Order
    //     {
    //         FirstName = command.FirstName,
    //         LastName = command.LastName,
    //         Status = command.Status,
    //         TotalCost = command.TotalCost,
    //         CreatedAt = DateTime.Now
    //     };

    //     await context.Orders.AddAsync(order);
    //     await context.SaveChangesAsync();

    //     return order;
    // }
}