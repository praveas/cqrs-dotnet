# OrderAPI - Phase 6 Documentation
## Event-Driven Architecture (Implemented)

**Version**: v0.6.0-phase6  
**Date**: September 4, 2025  
**Status**: ✅ Implementation Complete  

---

## 🎯 Phase 6 Overview

Phase 6 introduces event-driven architecture with domain events, allowing for loose coupling between different parts of the system and enabling complex business workflows through events.

### ✅ Implemented Features
- ✅ **Domain Events**: OrderCreatedEvent implemented
- ✅ **Event Publisher**: IEventPublisher interface with ConsoleEventPublisher
- ✅ **Handler Integration**: CreateOrderCommandHandler publishes events
- ✅ **Order Summaries**: New OrderSummaryDto and query handler
- ✅ **API Endpoints**: GET /api/orders endpoint for summaries
- ✅ **Error Handling**: Enhanced with try-catch validation handling

### Key Improvements from Phase 4
- ✅ **Event-Driven Side Effects**: Events published after successful operations
- ✅ **Loose Coupling**: Event publishers decoupled from business logic
- ✅ **Enhanced Queries**: OrderSummaryDto for efficient list operations
- ✅ **Better Error Handling**: Structured exception handling with proper responses

---

## 🏗️ Event-Driven Architecture

```
┌─────────────────┐    ┌──────────────────┐    ┌─────────────────┐    ┌─────────────────┐
│   HTTP Client   │    │   Minimal API    │    │    Handlers     │    │     Events      │
│                 │    │                  │    │                 │    │                 │
│ CreateOrder     │───▶│  POST /orders    │───▶│ CreateOrder     │───▶│ OrderCreated    │
│                 │    │                  │    │    Handler      │    │     Event       │
│                 │    │                  │    │                 │    │        │        │
│                 │    │                  │    │                 │    │        ▼        │
│                 │    │                  │    │                 │    ┌─────────────────┐
│                 │    │                  │    │                 │    │ Event Handlers  │
│                 │    │                  │    │                 │    │                 │
│                 │    │                  │    │                 │    │ • Send Email    │
│                 │    │                  │    │                 │    │ • Update Stock  │
---

## 💻 Current Implementation

### OrderCreatedEvent (Implemented)
```csharp
// File: Events/OrderCreatedEvent.cs
public record OrderCreatedEvent
(
    int OrderId,
    string FirstName,
    string LastName,
    decimal TotalCost
);
```

### Event Publisher Interface (Implemented)
```csharp
// File: Events/IEventPublisher.cs
public interface IEventPublisher
{
    Task PublishAsync<TEvent>(TEvent evnt);
}
```

### Console Event Publisher (Implemented)
```csharp
// File: Events/ConsoleEventPublisher.cs
public class ConsoleEventPublisher : IEventPublisher
{
    public Task PublishAsync<TEvent>(TEvent evnt)
    {
        Console.WriteLine($"--> Event Published: {evnt}");
        return Task.CompletedTask;
    }
}
```

### OrderSummaryDto (Implemented)
```csharp
// File: Dtos/OrderSummaryDto.cs
public record OrderSummaryDto
(
    int OrderId,
    string CustomerName,
    string Status,
    decimal TotalCost
);
```

### Order Summaries Query and Handler (Implemented)
```csharp
// File: Queries/GetOrderSummariesQuery.cs
public record GetOrderSummariesQuery();

// File: Handlers/GetOrderSummariesQueryHandler.cs
public class GetOrderSummariesQueryHandler : IQueryHandler<GetOrderSummariesQuery, List<OrderSummaryDto>>
{
    private readonly AppDbContext _context;
    
    public GetOrderSummariesQueryHandler(AppDbContext context)
    {
        _context = context;
    }
    
    public async Task<List<OrderSummaryDto>?> HandleAsync(GetOrderSummariesQuery query)
    {
        return await _context.Orders
            .Select(o => new OrderSummaryDto(
                o.Id,
                $"{o.FirstName} {o.LastName}",
                o.Status,
                o.TotalCost
            )).ToListAsync();
    }
}
```
    }
```

### Updated CreateOrderCommandHandler (Implemented)
```csharp
// File: Handlers/CreateOrderCommandHandler.cs
public class CreateOrderCommandHandler : ICommandHandler<CreateOrderCommand, OrderDto>
{
    private readonly AppDbContext _context;
    private readonly IValidator<CreateOrderCommand> _validator;
    private readonly IEventPublisher _eventPublisher;

    public CreateOrderCommandHandler(AppDbContext context, IValidator<CreateOrderCommand> validator, IEventPublisher eventPublisher)
    {
        _context = context;
        _validator = validator;
        _eventPublisher = eventPublisher;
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

        // Publish OrderCreatedEvent
        var orderCreatedEvent = new OrderCreatedEvent(
            order.Id,
            order.FirstName,
            order.LastName,
            order.TotalCost
        );

        await _eventPublisher.PublishAsync(orderCreatedEvent);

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

### Service Registration (Implemented)
```csharp
// File: Program.cs
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlite(builder.Configuration.GetConnectionString("BaseConnection"))
);

// Register handlers
builder.Services.AddScoped<ICommandHandler<CreateOrderCommand, OrderDto>, CreateOrderCommandHandler>();
builder.Services.AddScoped<IQueryHandler<GetOrderByIdQuery, OrderDto>, GetOrderByIdQueryHandler>();

// Register FluentValidation validators
builder.Services.AddScoped<IValidator<CreateOrderCommand>, CreateOrderCommandValidator>();

// Register Order Summaries Query Handler
builder.Services.AddScoped<IQueryHandler<GetOrderSummariesQuery, List<OrderSummaryDto>>, GetOrderSummariesQueryHandler>();

// Register Event Publisher
builder.Services.AddSingleton<IEventPublisher, ConsoleEventPublisher>();

var app = builder.Build();
```

### Enhanced API Endpoints (Implemented)
```csharp
// POST /api/orders with error handling
app.MapPost("api/orders", async (ICommandHandler<CreateOrderCommand, OrderDto> handler, CreateOrderCommand command) =>
{
    try
    {
        var createdOrder = await handler.HandleAsync(command);
        if (createdOrder == null)
        {
            return Results.BadRequest("Failed to create order");
        }
        return Results.Created($"/api/orders/{createdOrder.Id}", createdOrder);
    }
    catch (ValidationException ex)
    {
        var errors = ex.Errors.Select(e => new { e.PropertyName, e.ErrorMessage });
        return Results.BadRequest(errors);
    }
});

// GET /api/orders (new endpoint for summaries)
app.MapGet("api/orders", async (IQueryHandler<GetOrderSummariesQuery, List<OrderSummaryDto>> handler) =>
{
    var summaries = await handler.HandleAsync(new GetOrderSummariesQuery());
    return Results.Ok(summaries);
});

// GET /api/orders/{id} (existing)
app.MapGet("api/orders/{id}", async (IQueryHandler<GetOrderByIdQuery, OrderDto> handler, int id) =>
{
    var order = await handler.HandleAsync(new GetOrderByIdQuery(id));
    if (order == null)
    {
        return Results.NotFound();
    }
    return Results.Ok(order);
});
```

---

## 🎉 Phase 6 Implementation Complete

### What's Working Now
1. **✅ Event-Driven Architecture**: OrderCreatedEvent published after order creation
2. **✅ Event Publisher**: ConsoleEventPublisher logs events to console
3. **✅ Order Summaries**: New DTO and query handler for efficient list operations
4. **✅ Enhanced API**: GET /api/orders endpoint for order summaries
5. **✅ Better Error Handling**: Structured exception handling with proper error responses
6. **✅ Dependency Injection**: All services properly registered

### Event Flow
1. **Order Creation**: CreateOrderCommand → Validation → Save to DB
2. **Event Publishing**: OrderCreatedEvent published with order details
3. **Console Logging**: Event logged to console (ready for more sophisticated handlers)

### API Endpoints Available
- **POST /api/orders**: Create order (with validation and events)
- **GET /api/orders**: Get order summaries (new)
- **GET /api/orders/{id}**: Get specific order details

### Benefits Achieved
- 🔒 **Loose Coupling**: Events enable decoupled side effects
- 🧪 **Extensible**: Easy to add new event handlers
- 🏗️ **Observable**: Console logging shows event flow
- 🔄 **Foundation**: Ready for distributed event processing

---

## 🚀 Next Phase: Advanced Event Handling
Phase 6 provides the foundation for more sophisticated event processing:
- Multiple event handlers per event
- Event persistence and replay
- Distributed event processing
- Event sourcing patterns
- Compensation and saga patterns

**Ready for Enhancement**: ✅ Basic events ✅ Event publishing ✅ Handler integration ✅ Order summaries

---

*Phase 6 Documentation - Event-Driven Architecture Complete* ✅  
*Previous: [Phase 4 - CQRS with Validation](PROJECT_DOCUMENTATION_PHASE4.md)*  
*Next: [Phase 7 - Separate Read/Write Databases](PROJECT_DOCUMENTATION_PHASE7.md)*
```

### Event Infrastructure

**IDomainEvent.cs**
```csharp
public interface IDomainEvent
{
    DateTime OccurredAt => DateTime.UtcNow;
}
```

**IEventHandler.cs**
```csharp
public interface IEventHandler<in TEvent> where TEvent : IDomainEvent
{
    Task Handle(TEvent @event, CancellationToken cancellationToken = default);
}
```

**EventBus.cs**
```csharp
public interface IEventBus
{
    Task PublishAsync<T>(T @event, CancellationToken cancellationToken = default) where T : IDomainEvent;
}

public class InMemoryEventBus : IEventBus
{
    private readonly IServiceProvider _serviceProvider;
    
    public InMemoryEventBus(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }
    
    public async Task PublishAsync<T>(T @event, CancellationToken cancellationToken = default) where T : IDomainEvent
    {
        var handlers = _serviceProvider.GetServices<IEventHandler<T>>();
        
        var tasks = handlers.Select(handler => handler.Handle(@event, cancellationToken));
        await Task.WhenAll(tasks);
    }
}
```

---

## 🔧 Event Handlers

### Email Notification Handler
```csharp
public class OrderCreatedEmailHandler : IEventHandler<OrderCreatedEvent>
{
    private readonly IEmailService _emailService;
    private readonly ILogger<OrderCreatedEmailHandler> _logger;
    
    public OrderCreatedEmailHandler(IEmailService emailService, ILogger<OrderCreatedEmailHandler> logger)
    {
        _emailService = emailService;
        _logger = logger;
    }
    
    public async Task Handle(OrderCreatedEvent @event, CancellationToken cancellationToken = default)
    {
        try
        {
            var emailContent = new EmailContent
            {
                To = @event.CustomerEmail,
                Subject = $"Order Confirmation - {@event.OrderNumber}",
                Body = GenerateOrderConfirmationEmail(@event)
            };
            
            await _emailService.SendAsync(emailContent, cancellationToken);
            
            _logger.LogInformation("Order confirmation email sent for order {OrderId}", @event.OrderId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send order confirmation email for order {OrderId}", @event.OrderId);
            // Event handling failures should not fail the main operation
        }
    }
    
    private static string GenerateOrderConfirmationEmail(OrderCreatedEvent @event)
    {
        return $"""
            Dear {@event.CustomerName},
            
            Thank you for your order!
            
            Order Details:
            Order Number: {@event.OrderNumber}
            Total Amount: {@event.TotalAmount:C}
            Order Date: {@event.CreatedAt:yyyy-MM-dd HH:mm}
            
            We'll notify you when your order ships.
            
            Best regards,
            OrderAPI Team
            """;
    }
}
```

### Inventory Management Handler
```csharp
public class OrderCreatedInventoryHandler : IEventHandler<OrderCreatedEvent>
{
    private readonly IInventoryService _inventoryService;
    private readonly ILogger<OrderCreatedInventoryHandler> _logger;
    
    public OrderCreatedInventoryHandler(IInventoryService inventoryService, ILogger<OrderCreatedInventoryHandler> logger)
    {
        _inventoryService = inventoryService;
        _logger = logger;
    }
    
    public async Task Handle(OrderCreatedEvent @event, CancellationToken cancellationToken = default)
    {
        try
        {
            await _inventoryService.ReserveItemsForOrderAsync(@event.OrderId, cancellationToken);
            
            _logger.LogInformation("Inventory reserved for order {OrderId}", @event.OrderId);
        }
        catch (InsufficientStockException ex)
        {
            _logger.LogWarning("Insufficient stock for order {OrderId}: {Message}", @event.OrderId, ex.Message);
            
            // Emit compensation event
            var compensationEvent = new OrderInventoryReservationFailedEvent(@event.OrderId, ex.Message);
            await PublishCompensationEvent(compensationEvent);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to reserve inventory for order {OrderId}", @event.OrderId);
            throw; // Critical failure - should trigger compensation
        }
    }
}
```

### Audit Log Handler
```csharp
public class OrderAuditLogHandler : IEventHandler<OrderCreatedEvent>, 
                                   IEventHandler<OrderStatusChangedEvent>,
                                   IEventHandler<OrderCancelledEvent>
{
    private readonly AppDbContext _context;
    private readonly ILogger<OrderAuditLogHandler> _logger;
    
    public OrderAuditLogHandler(AppDbContext context, ILogger<OrderAuditLogHandler> logger)
    {
        _context = context;
        _logger = logger;
    }
    
    public async Task Handle(OrderCreatedEvent @event, CancellationToken cancellationToken = default)
    {
        var auditEntry = new AuditLog
        {
            EntityType = "Order",
            EntityId = @event.OrderId,
            Action = "Created",
            Details = $"Order {@event.OrderNumber} created for customer {@event.CustomerName}",
            Amount = @event.TotalAmount,
            CreatedAt = @event.OccurredAt
        };
        
        await _context.AuditLogs.AddAsync(auditEntry, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        
        _logger.LogInformation("Audit log created for order creation {OrderId}", @event.OrderId);
    }
    
    public async Task Handle(OrderStatusChangedEvent @event, CancellationToken cancellationToken = default)
    {
        var auditEntry = new AuditLog
        {
            EntityType = "Order",
            EntityId = @event.OrderId,
            Action = "StatusChanged",
            Details = $"Order {@event.OrderNumber} status changed from {@event.OldStatus} to {@event.NewStatus}",
            CreatedAt = @event.OccurredAt
        };
        
        await _context.AuditLogs.AddAsync(auditEntry, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }
    
    public async Task Handle(OrderCancelledEvent @event, CancellationToken cancellationToken = default)
    {
        var auditEntry = new AuditLog
        {
            EntityType = "Order",
            EntityId = @event.OrderId,
            Action = "Cancelled",
            Details = $"Order {@event.OrderNumber} cancelled. Reason: {@event.Reason}",
            CreatedAt = @event.OccurredAt
        };
        
        await _context.AuditLogs.AddAsync(auditEntry, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
```

---

## 🔌 Updated Command Handlers

### Enhanced CreateOrderCommandHandler
```csharp
public class CreateOrderCommandHandler
{
    public static async Task<Order> Handle(
        CreateOrderCommand command, 
        AppDbContext context, 
        IEventBus eventBus)
    {
        // Create order (existing logic)
        var order = new Order
        {
            FirstName = command.FirstName,
            LastName = command.LastName,
            Status = "Pending",
            TotalCost = command.TotalCost,
            CreatedAt = DateTime.UtcNow
        };

        await context.Orders.AddAsync(order);
        await context.SaveChangesAsync();

        // Emit domain event
        var orderCreatedEvent = new OrderCreatedEvent(
            order.Id,
            $"ORD-{order.Id:D6}",
            1, // CustomerId (would come from command in real scenario)
            $"{command.FirstName} {command.LastName}",
            "customer@example.com", // Would come from customer lookup
            command.TotalCost,
            order.CreatedAt
        );

        await eventBus.PublishAsync(orderCreatedEvent);

        return order;
    }
}
```

---

## 🔧 Service Registration

### Program.cs with Event Bus
```csharp
var builder = WebApplication.CreateBuilder(args);

// Existing services
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlite(builder.Configuration.GetConnectionString("BaseConnection"))
);

// Event infrastructure
builder.Services.AddSingleton<IEventBus, InMemoryEventBus>();

// Event handlers
builder.Services.AddTransient<IEventHandler<OrderCreatedEvent>, OrderCreatedEmailHandler>();
builder.Services.AddTransient<IEventHandler<OrderCreatedEvent>, OrderCreatedInventoryHandler>();
builder.Services.AddTransient<IEventHandler<OrderCreatedEvent>, OrderAuditLogHandler>();
builder.Services.AddTransient<IEventHandler<OrderStatusChangedEvent>, OrderAuditLogHandler>();
builder.Services.AddTransient<IEventHandler<OrderCancelledEvent>, OrderAuditLogHandler>();

// Supporting services
builder.Services.AddTransient<IEmailService, EmailService>();
builder.Services.AddTransient<IInventoryService, InventoryService>();

var app = builder.Build();

// Updated endpoint with event bus
app.MapPost("api/orders", async (
    AppDbContext context, 
    CreateOrderDto dto,
    IValidator<CreateOrderCommand> validator,
    IEventBus eventBus) =>
{
    var command = dto.ToCommand();
    
    var validationResult = await validator.ValidateAsync(command);
    if (!validationResult.IsValid)
    {
        return Results.ValidationProblem(validationResult.ToValidationProblem().Errors);
    }
    
    var order = await CreateOrderCommandHandler.Handle(command, context, eventBus);
    var orderDto = order.ToDto();
    
    return Results.Created($"/api/orders/{order.Id}", orderDto);
});

app.Run();
```

---

## 🎉 Benefits of Event-Driven Architecture

### 1. Decoupling
```csharp
// Without events: Tightly coupled
public async Task<Order> CreateOrder(CreateOrderCommand command)
{
    var order = new Order(command);
    await _repository.SaveAsync(order);
    
    // Tightly coupled side effects
    await _emailService.SendOrderConfirmation(order);
    await _inventoryService.ReserveItems(order);
    await _auditService.LogOrderCreation(order);
    
    return order;
}

// With events: Loosely coupled
public async Task<Order> CreateOrder(CreateOrderCommand command)
{
    var order = new Order(command);
    await _repository.SaveAsync(order);
    
    // Single responsibility - just emit the event
    await _eventBus.PublishAsync(new OrderCreatedEvent(order));
    
    return order;
}
```

### 2. Resilience
- **Fault Isolation**: Event handler failures don't affect main operation
- **Retry Logic**: Failed event processing can be retried
- **Compensation**: Failed operations can trigger compensation events

### 3. Scalability
- **Async Processing**: Side effects processed asynchronously  
- **Load Distribution**: Event handlers can be distributed across services
- **Event Sourcing Ready**: Foundation for event sourcing patterns

---

## 🧪 Testing Events

### Unit Testing Event Handlers
```csharp
[Test]
public async Task OrderCreatedEmailHandler_Should_Send_Email_When_Order_Created()
{
    // Arrange
    var emailService = new Mock<IEmailService>();
    var logger = new Mock<ILogger<OrderCreatedEmailHandler>>();
    var handler = new OrderCreatedEmailHandler(emailService.Object, logger.Object);
    
    var orderCreatedEvent = new OrderCreatedEvent(
        1, "ORD-000001", 1, "John Doe", "john@example.com", 99.99m, DateTime.UtcNow);
    
    // Act
    await handler.Handle(orderCreatedEvent);
    
    // Assert
    emailService.Verify(x => x.SendAsync(
        It.Is<EmailContent>(e => e.To == "john@example.com" && e.Subject.Contains("ORD-000001")),
        It.IsAny<CancellationToken>()), Times.Once);
}
```

---

*Phase 6 Documentation - Event-Driven Architecture* 🔄  
*Previous: [Phase 5 - Enhanced Order Management](PROJECT_DOCUMENTATION_PHASE5.md)*  
*Next: [Phase 7 - CQRS with Separate Databases](PROJECT_DOCUMENTATION_PHASE7.md)*
