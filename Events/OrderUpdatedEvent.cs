using MediatR;

public record OrderUpdatedEvent(
    int OrderId,
    string FirstName,
    string LastName,
    string NewStatus,
    decimal TotalCost,
    string OldStatus,
    DateTime UpdatedAt
) : INotification;