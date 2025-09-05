public record UpdateOrderDto(
    string FirstName,
    string LastName,
    string Status,
    decimal TotalCost
);

// Extension method to convert DTO to Command
public static class UpdateOrderDtoExtensions
{
    public static UpdateOrderCommand ToCommand(this UpdateOrderDto dto, int id)
    {
        return new UpdateOrderCommand(id, dto.FirstName, dto.LastName, dto.Status, dto.TotalCost);
    }
}
