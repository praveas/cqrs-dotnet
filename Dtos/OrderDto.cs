public record OrderDto
(
    int Id,
    string FirstName,
    string LastName,
    string Status,
    DateTime CreatedAt,
    decimal TotalCost
);
// Similar to Order model but without setters and using record type for immutability
// Why Dto? - Maintain external contracts without exposing internal models