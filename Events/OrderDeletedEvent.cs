using MediatR;

public record OrderDeletedEvent(
    int OrderId,
    string FirstName,
    string LastName,
    string Status,
    decimal TotalCost,
    DateTime DeletedAt
) : INotification;
