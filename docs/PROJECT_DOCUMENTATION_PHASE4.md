# OrderAPI - Phase 4 Documentation
## CQRS with Validation (Implemented)

**Version**: v0.4.0-phase4  
**Date**: September 4, 2025  
**Status**: ✅ Implementation Complete  

---

## 📋 Table of Contents
1. [Phase 4 Overview](#phase-4-overview)
2. [FluentValidation Architecture](#fluentvalidation-architecture)
3. [Validation Implementation](#validation-implementation)
4. [Error Handling](#error-handling)
5. [Business Rules](#business-rules)
6. [Integration with API](#integration-with-api)

---

## 🎯 Phase 4 Overview

### What is Phase 4?
Phase 4 introduces comprehensive validation using FluentValidation, moving beyond simple data annotations to complex business rules and custom validation logic.

### ✅ Implemented Features
- ✅ **FluentValidation Integration**: FluentValidation 12.0.0 package added
- ✅ **Command Validation**: CreateOrderCommandValidator with business rules
- ✅ **Handler Integration**: Validation integrated into CreateOrderCommandHandler
- ✅ **Dependency Injection**: Validators registered in DI container
- ✅ **Database Migration**: Initial migration created for Orders table

### Key Improvements from Phase 3
- ✅ **Robust Validation**: Complex validation rules and business logic
- ✅ **Better Error Messages**: Custom error messages with ValidationException
- ✅ **Separation of Concerns**: Validation logic separated from handlers
- ✅ **Testable Validation**: Validators can be unit tested independently
- ✅ **Integration**: Validation happens before business logic execution

---

## 🏗️ FluentValidation Architecture

```
┌─────────────────┐    ┌──────────────────┐    ┌─────────────────┐    ┌─────────────────┐    ┌─────────────────┐    ┌─────────────────┐
│   HTTP Client   │    │   Minimal API    │    │   Validators    │    │      DTOs       │    │    Handlers     │    │   SQLite DB     │
│                 │    │                  │    │                 │    │                 │    │                 │    │                 │
│ CreateOrderDto  │───▶│  MapPost()       │───▶│ CreateOrderDto  │───▶│ CreateOrderCmd  │───▶│ CreateOrderCmd  │───▶│   Orders Table  │
│                 │    │                  │    │   Validator     │    │                 │    │    Handler      │    │                 │
│                 │    │                  │    │      │          │    │                 │    │                 │    │                 │
│                 │    │                  │    │  ✓ Valid?       │    │                 │    │                 │    │                 │
│                 │    │                  │    │  ✗ Return 400   │    │                 │    │                 │    │                 │
│ GET /orders/id  │───▶│  MapGet()        │───▶│ GetOrderByIdQ   │───▶│ GetOrderByIdQ   │───▶│ GetOrderByIdQ   │───▶│                 │
│                 │    │                  │    │   Validator     │    │   Query         │    │    Handler      │    │                 │
└─────────────────┘    └──────────────────┘    └─────────────────┘    └─────────────────┘    └─────────────────┘    └─────────────────┘
```

---

## 💻 Current Implementation

### FluentValidation Package (Implemented)
```xml
<!-- OrderAPI.csproj -->
<PackageReference Include="FluentValidation" Version="12.0.0" />
```

### Command Validator (Implemented)
```csharp
// File: Commands/CreateOrderCommandValidator.cs
using FluentValidation;

public class CreateOrderCommandValidator : AbstractValidator<CreateOrderCommand>
{
    public CreateOrderCommandValidator()
    {
        RuleFor(x => x.FirstName).NotEmpty();
        RuleFor(x => x.LastName).NotEmpty();
        RuleFor(x => x.Status).NotEmpty();
        RuleFor(x => x.TotalCost).GreaterThan(0);
    }
}
```

### Updated Handler with Validation (Implemented)
```csharp
// File: Handlers/CreateOrderCommandHandler.cs
using FluentValidation;

public class CreateOrderCommandHandler : ICommandHandler<CreateOrderCommand, OrderDto>
{
    private readonly AppDbContext _context;
    private readonly IValidator<CreateOrderCommand> _validator;

    public CreateOrderCommandHandler(AppDbContext context, IValidator<CreateOrderCommand> validator)
    {
        _context = context;
        _validator = validator;
    }

    public async Task<OrderDto?> HandleAsync(CreateOrderCommand command)
    {
        var validationResult = await _validator.ValidateAsync(command);

        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }

        var order = new Order
        {
            FirstName = command.FirstName,
            LastName = command.LastName,
            Status = command.Status,
            TotalCost = command.TotalCost,
            CreatedAt = DateTime.Now
        };

        await _context.Orders.AddAsync(order);
        await _context.SaveChangesAsync();

        return new OrderDto(
            order.Id,
            order.FirstName,
            order.LastName,
            order.Status,
            order.CreatedAt,
            order.TotalCost
        );
    }
}
```

### Dependency Injection Registration (Implemented)
```csharp
// File: Program.cs
using FluentValidation;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlite(builder.Configuration.GetConnectionString("BaseConnection"))
);

// Register handlers
builder.Services.AddScoped<ICommandHandler<CreateOrderCommand, OrderDto>, CreateOrderCommandHandler>();
builder.Services.AddScoped<IQueryHandler<GetOrderByIdQuery, OrderDto>, GetOrderByIdQueryHandler>();

// Register FluentValidation validators
builder.Services.AddScoped<IValidator<CreateOrderCommand>, CreateOrderCommandValidator>();

var app = builder.Build();
```

### Database Migration (Implemented)
```csharp
// File: Migrations/20250904044456_InitialMigration.cs
protected override void Up(MigrationBuilder migrationBuilder)
{
    migrationBuilder.CreateTable(
        name: "Orders",
        columns: table => new
        {
            Id = table.Column<int>(type: "INTEGER", nullable: false)
                .Annotation("Sqlite:Autoincrement", true),
            FirstName = table.Column<string>(type: "TEXT", nullable: false),
            LastName = table.Column<string>(type: "TEXT", nullable: false),
            Status = table.Column<string>(type: "TEXT", nullable: false),
            CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
            TotalCost = table.Column<decimal>(type: "TEXT", nullable: false)
        },
        constraints: table =>
        {
            table.PrimaryKey("PK_Orders", x => x.Id);
        });
}
```

---

## 🎉 Phase 4 Implementation Complete

### What's Working Now
1. **✅ FluentValidation Integration**: Package installed and configured
2. **✅ Command Validation**: CreateOrderCommand validated before processing
3. **✅ Handler Integration**: Validation integrated into handler workflow
4. **✅ Error Handling**: ValidationException thrown for invalid commands
5. **✅ Dependency Injection**: Validators properly registered in DI container
6. **✅ Database Ready**: Migration created and ready for database operations

### Validation Rules Implemented
- **FirstName**: Must not be empty
- **LastName**: Must not be empty  
- **Status**: Must not be empty
- **TotalCost**: Must be greater than 0

### Benefits Achieved
- 🔒 **Input Validation**: Commands validated before business logic
- 🧪 **Testable**: Validators can be unit tested independently
- 🏗️ **Maintainable**: Validation rules separated from business logic
- 🔄 **Extensible**: Easy to add more validation rules

---

## 🚀 Next Phase: Advanced Validation
Phase 4 provides the foundation for more advanced validation features:
- Custom validation messages with better formatting
- Conditional validation rules based on business logic
- Cross-field validation for complex scenarios
- Business rule validation for domain-specific rules
- Better error response formatting for API consumers

**Ready for Enhancement**: ✅ Basic validation ✅ FluentValidation setup ✅ Handler integration

---

*Phase 4 Documentation - Validation Implementation Complete* ✅  
*Previous: [Phase 3 - CQRS with DTOs](PROJECT_DOCUMENTATION_PHASE3.md)*  
*Next: [Phase 5 - CQRS with MediatR](PROJECT_DOCUMENTATION_PHASE5.md)*
```

### Command Validators

**CreateOrderCommandValidator.cs**
```csharp
using FluentValidation;

public class CreateOrderCommandValidator : AbstractValidator<CreateOrderCommand>
{
    public CreateOrderCommandValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty()
            .WithMessage("First name is required")
            .Length(2, 50)
            .WithMessage("First name must be between 2 and 50 characters")
            .Matches("^[a-zA-Z\\s]+$")
            .WithMessage("First name can only contain letters and spaces");

        RuleFor(x => x.LastName)
            .NotEmpty()
            .WithMessage("Last name is required")
            .Length(2, 50)
            .WithMessage("Last name must be between 2 and 50 characters")
            .Matches("^[a-zA-Z\\s]+$")
            .WithMessage("Last name can only contain letters and spaces");

        RuleFor(x => x.Status)
            .NotEmpty()
            .WithMessage("Status is required")
            .Must(BeValidStatus)
            .WithMessage("Status must be one of: Pending, Processing, Completed, Cancelled");

        RuleFor(x => x.TotalCost)
            .GreaterThan(0)
            .WithMessage("Total cost must be greater than 0")
            .LessThanOrEqualTo(999999.99m)
            .WithMessage("Total cost cannot exceed $999,999.99");
    }

    private static bool BeValidStatus(string status)
    {
        var validStatuses = new[] { "Pending", "Processing", "Completed", "Cancelled" };
        return validStatuses.Contains(status);
    }
}
```

**GetOrderByIdQueryValidator.cs**
```csharp
public class GetOrderByIdQueryValidator : AbstractValidator<GetOrderByIdQuery>
{
    public GetOrderByIdQueryValidator()
    {
        RuleFor(x => x.OrderId)
            .GreaterThan(0)
            .WithMessage("Order ID must be greater than 0");
    }
}
```

### Business Rule Validators

**OrderBusinessRuleValidator.cs**
```csharp
public class OrderBusinessRuleValidator : AbstractValidator<CreateOrderCommand>
{
    public OrderBusinessRuleValidator()
    {
        RuleFor(x => x)
            .MustAsync(BeUniqueOrder)
            .WithMessage("An order with similar details already exists");
            
        RuleFor(x => x.TotalCost)
            .Must(BeReasonableAmount)
            .WithMessage("Order amount seems unusually high, please verify");
    }

    private async Task<bool> BeUniqueOrder(CreateOrderCommand command, CancellationToken cancellationToken)
    {
        // Check for duplicate orders within last 5 minutes
        // This would require access to the database context
        return true; // Simplified for example
    }

    private static bool BeReasonableAmount(decimal amount)
    {
        // Business rule: Flag orders over $10,000 for review
        return amount <= 10000;
    }
}
```

---

## 🔧 Error Handling

### Validation Result Processing

**ValidationExtensions.cs**
```csharp
using FluentValidation.Results;

public static class ValidationExtensions
{
    public static ValidationProblem ToValidationProblem(this ValidationResult result)
    {
        var errors = result.Errors
            .GroupBy(x => x.PropertyName)
            .ToDictionary(
                group => group.Key,
                group => group.Select(error => error.ErrorMessage).ToArray()
            );

        return new ValidationProblem(errors)
        {
            Title = "Validation failed",
            Status = 400,
            Detail = "One or more validation errors occurred."
        };
    }
}
```

### Custom Validation Problem

**ValidationProblem.cs**
```csharp
public class ValidationProblem : ProblemDetails
{
    public ValidationProblem(IDictionary<string, string[]> errors)
    {
        Errors = errors ?? throw new ArgumentNullException(nameof(errors));
    }

    public IDictionary<string, string[]> Errors { get; }
}
```

---

## 🔌 Updated API Implementation

### Program.cs with Validation
```csharp
using FluentValidation;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlite(builder.Configuration.GetConnectionString("BaseConnection"))
);

// Register validators
builder.Services.AddValidatorsFromAssemblyContaining<CreateOrderCommandValidator>();

var app = builder.Build();

// Create Order with Validation
app.MapPost("api/orders", async (
    AppDbContext context, 
    CreateOrderDto dto,
    IValidator<CreateOrderCommand> validator) =>
{
    var command = dto.ToCommand();
    
    // Validate command
    var validationResult = await validator.ValidateAsync(command);
    if (!validationResult.IsValid)
    {
        return Results.ValidationProblem(validationResult.ToValidationProblem().Errors);
    }
    
    // Process valid command
    var order = await CreateOrderCommandHandler.Handle(command, context);
    if (order == null)
    {
        return Results.Problem("Failed to create order", statusCode: 500);
    }
    
    var orderDto = order.ToDto();
    return Results.Created($"/api/orders/{order.Id}", orderDto);
})
.WithName("CreateOrder")
.WithSummary("Creates a new order")
.WithOpenApi();

// Get Order with Validation
app.MapGet("api/orders/{id}", async (
    AppDbContext context, 
    int id,
    IValidator<GetOrderByIdQuery> validator) =>
{
    var query = new GetOrderByIdQuery(id);
    
    // Validate query
    var validationResult = await validator.ValidateAsync(query);
    if (!validationResult.IsValid)
    {
        return Results.ValidationProblem(validationResult.ToValidationProblem().Errors);
    }
    
    // Process valid query
    var order = await GetOrderByIdQueryHandler.Handle(query, context);
    if (order == null)
    {
        return Results.NotFound($"Order with ID {id} not found");
    }
    
    var orderDto = order.ToDto();
    return Results.Ok(orderDto);
})
.WithName("GetOrderById")
.WithSummary("Gets an order by ID")
.WithOpenApi();

app.Run();
```

---

## 🔌 Enhanced Error Responses

### Validation Error Response
**Request:**
```json
{
    "firstName": "",
    "lastName": "D",
    "status": "InvalidStatus",
    "totalCost": -10
}
```

**Response (400 Bad Request):**
```json
{
    "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
    "title": "Validation failed",
    "status": 400,
    "detail": "One or more validation errors occurred.",
    "errors": {
        "FirstName": [
            "First name is required"
        ],
        "LastName": [
            "Last name must be between 2 and 50 characters"
        ],
        "Status": [
            "Status must be one of: Pending, Processing, Completed, Cancelled"
        ],
        "TotalCost": [
            "Total cost must be greater than 0"
        ]
    }
}
```

### Business Rule Error Response
```json
{
    "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
    "title": "Business rule validation failed",
    "status": 400,
    "detail": "The operation violates one or more business rules.",
    "errors": {
        "Order": [
            "An order with similar details already exists"
        ],
        "TotalCost": [
            "Order amount seems unusually high, please verify"
        ]
    }
}
```

---

## 🧪 Testing Validation

### Unit Testing Validators
```csharp
[TestFixture]
public class CreateOrderCommandValidatorTests
{
    private CreateOrderCommandValidator _validator;
    
    [SetUp]
    public void Setup()
    {
        _validator = new CreateOrderCommandValidator();
    }
    
    [Test]
    public void Should_Have_Error_When_FirstName_Is_Empty()
    {
        // Arrange
        var command = new CreateOrderCommand("", "Doe", "Pending", 99.99m);
        
        // Act
        var result = _validator.Validate(command);
        
        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == "FirstName");
    }
    
    [Test]
    public void Should_Have_Error_When_TotalCost_Is_Negative()
    {
        // Arrange
        var command = new CreateOrderCommand("John", "Doe", "Pending", -10);
        
        // Act
        var result = _validator.Validate(command);
        
        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == "TotalCost");
    }
    
    [Test]
    public void Should_Not_Have_Error_When_Command_Is_Valid()
    {
        // Arrange
        var command = new CreateOrderCommand("John", "Doe", "Pending", 99.99m);
        
        // Act
        var result = _validator.Validate(command);
        
        // Assert
        result.IsValid.Should().BeTrue();
    }
}
```

---

## 🎉 Benefits of Phase 4

### 1. Comprehensive Validation
```csharp
// Complex validation rules
RuleFor(x => x.Email)
    .NotEmpty()
    .EmailAddress()
    .MustAsync(BeUniqueEmail)
    .When(x => !string.IsNullOrEmpty(x.Email));

RuleFor(x => x.Age)
    .GreaterThanOrEqualTo(18)
    .When(x => x.RequiresAgeVerification);

// Conditional validation
RuleFor(x => x.CreditCardNumber)
    .NotEmpty()
    .CreditCard()
    .When(x => x.PaymentMethod == "CreditCard");
```

### 2. Business Rule Integration
```csharp
RuleFor(x => x)
    .MustAsync(async (order, cancellationToken) =>
    {
        // Complex business rule validation
        var existingOrders = await GetRecentOrders(order.CustomerId);
        return existingOrders.Count < 5; // Max 5 orders per day
    })
    .WithMessage("Customer has exceeded daily order limit");
```

### 3. Detailed Error Messages
```csharp
RuleFor(x => x.OrderDate)
    .GreaterThan(DateTime.Now.AddDays(-1))
    .WithMessage("Order date cannot be more than 1 day in the past")
    .LessThan(DateTime.Now.AddDays(30))
    .WithMessage("Order date cannot be more than 30 days in the future");
```

---

## 🚀 Next Phase Preview

### Moving to Phase 5: Enhanced Order Management
Phase 5 expands the order system with full CRUD operations and complex domain models:

**What Changes:**
- Complete CRUD operations (Create, Read, Update, Delete)
- Order items and customer entities
- Complex business logic
- Advanced querying capabilities

---

*Phase 4 Documentation - Comprehensive Validation* 🔄  
*Previous: [Phase 3 - CQRS with DTOs](PROJECT_DOCUMENTATION_PHASE3.md)*  
*Next: [Phase 5 - Enhanced Order Management](PROJECT_DOCUMENTATION_PHASE5.md)*
