using FluentValidation;

public class UpdateOrderCommandValidator : AbstractValidator<UpdateOrderCommand>
{
    public UpdateOrderCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0)
            .WithMessage("Order ID must be greater than 0");

        RuleFor(x => x.FirstName)
            .NotEmpty()
            .WithMessage("First name is required")
            .MaximumLength(50)
            .WithMessage("First name cannot exceed 50 characters");

        RuleFor(x => x.LastName)
            .NotEmpty()
            .WithMessage("Last name is required")
            .MaximumLength(50)
            .WithMessage("Last name cannot exceed 50 characters");

        RuleFor(x => x.Status)
            .NotEmpty()
            .WithMessage("Status is required")
            .Must(status => IsValidStatus(status))
            .WithMessage("Status must be one of: New, Pending, Processing, Shipped, Delivered, Cancelled");

        RuleFor(x => x.TotalCost)
            .GreaterThan(0)
            .WithMessage("Total cost must be greater than 0")
            .LessThanOrEqualTo(100000)
            .WithMessage("Total cost cannot exceed $100,000");
    }

    private static bool IsValidStatus(string status)
    {
        var validStatuses = new[] { "New", "Pending", "Processing", "Shipped", "Delivered", "Cancelled" };
        return validStatuses.Contains(status, StringComparer.OrdinalIgnoreCase);
    }
}
