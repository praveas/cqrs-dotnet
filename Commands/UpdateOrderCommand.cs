using MediatR;

public record UpdateOrderCommand(
    int Id,
    string FirstName, 
    string LastName, 
    string Status, 
    decimal TotalCost
) : IRequest<OrderDto?>;
