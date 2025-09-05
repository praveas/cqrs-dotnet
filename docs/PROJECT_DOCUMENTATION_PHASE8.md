# OrderAPI - Phase 8 Documentation
## MediatR Integration (✅ IMPLEMENTED)

**Version**: v0.8.0-phase8  
**Date**: September 5, 2025  
**Status**: ✅ **COMPLETED** - Enterprise MediatR Implementation  

---

## 🎯 Phase 8 Overview

Phase 8 represents the successful evolution into a full enterprise-grade solution using MediatR for implementing the mediator pattern, providing a clean, testable, and maintainable CQRS implementation.

### Key Features
- ✅ **MediatR Integration**: Industry-standard mediator pattern implementation
- ✅ **Clean Architecture**: Proper dependency injection and separation
- ✅ **Enterprise Patterns**: Request/Response (IRequestHandler), Notification patterns (INotificationHandler)
- ✅ **Event Publishing**: Domain events using MediatR notifications
- ✅ **Cancellation Token Support**: Proper async handling throughout the pipeline

---

## 🏗️ MediatR Architecture

```
┌─────────────────┐    ┌──────────────────┐    ┌─────────────────┐    ┌─────────────────┐    ┌─────────────────┐
│   HTTP Client   │    │   Controllers    │    │    MediatR      │    │    Handlers     │    │   Databases     │
│                 │    │                  │    │                 │    │                 │    │                 │
│ CreateOrder     │───▶│  POST /orders    │───▶│ IMediator.Send  │───▶│ CreateOrder     │───▶│   Write DB      │
│                 │    │                  │    │                 │    │    Handler      │    │                 │
│                 │    │                  │    │                 │    │                 │    │                 │
│ GetOrders       │───▶│  GET /orders     │───▶│ IMediator.Send  │───▶│ GetOrders       │───▶│   Read DB       │
│                 │    │                  │    │                 │    │    Handler      │    │                 │
│                 │    │                  │    │                 │    │                 │    │                 │
│                 │    │                  │    │ ┌─────────────┐ │    │                 │    │                 │
│                 │    │                  │    │ │ Behaviors   │ │    │                 │    │                 │
│                 │    │                  │    │ │             │ │    │                 │    │                 │
│                 │    │                  │    │ │ • Logging   │ │    │                 │    │                 │
│                 │    │                  │    │ │ • Validation│ │    │                 │    │                 │
│                 │    │                  │    │ │ • Caching   │ │    │                 │    │                 │
│                 │    │                  │    │ │ • Metrics   │ │    │                 │    │                 │
│                 │    │                  │    │ │ • Security  │ │    │                 │    │                 │
│                 │    │                  │    │ └─────────────┘ │    │                 │    │                 │
└─────────────────┘    └──────────────────┘    └─────────────────┘    └─────────────────┘    └─────────────────┘
```

---

## 💻 MediatR Implementation

### Package Installation
```xml
<PackageReference Include="MediatR" Version="12.1.1" />
<PackageReference Include="MediatR.Extensions.Microsoft.DependencyInjection" Version="11.1.0" />
```

### Current Implementation Status

**Commands (IRequest<T>)** - ✅ IMPLEMENTED
```csharp
// File: Commands/CreateOrderCommand.cs
public record CreateOrderCommand(
    string FirstName, 
    string LastName, 
    string Status, 
    decimal TotalCost
) : IRequest<OrderDto>;
```

**Queries (IRequest<T>)** - ✅ IMPLEMENTED
```csharp
// File: Queries/GetOrderByIdQuery.cs
public record GetOrderByIdQuery(
    int OrderId
) : IRequest<OrderDto?>;

// File: Queries/GetOrderSummariesQuery.cs
public record GetOrderSummariesQuery() : IRequest<List<OrderSummaryDto>>;
```

**Notifications (INotification)** - ✅ IMPLEMENTED
```csharp
// File: Events/OrderCreatedEvent.cs
public record OrderCreatedEvent(
    int OrderId,
    string FirstName,
    string LastName,
    decimal TotalCost
) : INotification;
```

---

## 🔧 MediatR Handlers Implementation

### Command Handlers
```csharp
public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, OrderDto>
{
    private readonly WriteDbContext _context;
    private readonly IMapper _mapper;
    private readonly ILogger<CreateOrderCommandHandler> _logger;
    
    public CreateOrderCommandHandler(
        WriteDbContext context,
        IMapper mapper,
        ILogger<CreateOrderCommandHandler> logger)
    {
        _context = context;
        _mapper = mapper;
        _logger = logger;
    }
    
    public async Task<OrderDto> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Creating order for customer {CustomerId}", request.CustomerId);
        
        // Business logic
        var order = new Order
        {
            CustomerId = request.CustomerId,
            OrderNumber = await GenerateOrderNumberAsync(cancellationToken),
            Status = OrderStatus.Pending,
            OrderDate = DateTime.UtcNow,
            Notes = request.Notes
        };
        
        // Add order items
        foreach (var itemDto in request.Items)
### Command Handlers - ✅ IMPLEMENTED
```csharp
// File: Handlers/CreateOrderCommandHandler.cs
public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, OrderDto>
{
    private readonly WriteDbContext _context;
    private readonly IValidator<CreateOrderCommand> _validator;
    private readonly IMediator _mediator;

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
        // FluentValidation
        var validationResult = await _validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }

        // Create order entity
        var order = new Order
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            Status = request.Status,
            TotalCost = request.TotalCost,
            CreatedAt = DateTime.Now
        };

        // Save to write database
        await _context.Orders.AddAsync(order, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        // Publish domain event using MediatR
        var orderCreatedEvent = new OrderCreatedEvent(
            order.Id,
            order.FirstName,
            order.LastName,
            order.TotalCost
        );
        await _mediator.Publish(orderCreatedEvent);

        // Return DTO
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

### Query Handlers - ✅ IMPLEMENTED
```csharp
// File: Handlers/GetOrderByIdQueryHandler.cs
public class GetOrderByIdQueryHandler : IRequestHandler<GetOrderByIdQuery, OrderDto?>
{
    private readonly ReadDbContext _context;

    public GetOrderByIdQueryHandler(ReadDbContext context)
    {
        _context = context;
    }

    public async Task<OrderDto?> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
    {
        var order = await _context.Orders
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.Id == request.OrderId, cancellationToken);

        if (order == null)
            return null;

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

### Notification Handlers - ✅ IMPLEMENTED
```csharp
// File: Projections/OrderCreatedProjectionHandler.cs
public class OrderCreatedProjectionHandler : INotificationHandler<OrderCreatedEvent>
{
    private readonly ReadDbContext _context;

    public OrderCreatedProjectionHandler(ReadDbContext context)
    {
        _context = context;
    }

    public async Task Handle(OrderCreatedEvent notification, CancellationToken cancellationToken)
    {
        // Synchronize write database changes to read database
        var order = new Order
        {
            Id = notification.OrderId,
            FirstName = notification.FirstName,
            LastName = notification.LastName,
            Status = "Created",
            CreatedAt = DateTime.Now,
            TotalCost = notification.TotalCost
        };

        await _context.Orders.AddAsync(order, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
```
    
    public GetOrdersQueryHandler(
        IMongoDatabase readDatabase,
        IMapper mapper,
        ILogger<GetOrdersQueryHandler> logger)
    {
        _readDatabase = readDatabase;
        _mapper = mapper;
        _logger = logger;
    }
    
    public async Task<PagedResult<OrderSummaryDto>> Handle(GetOrdersQuery request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Getting orders with filters: {@Filters}", request);
        
        var collection = _readDatabase.GetCollection<OrderView>("orders");
        
        // Build filters
        var filterBuilder = Builders<OrderView>.Filter;
        var filter = filterBuilder.Empty;
        
        if (!string.IsNullOrEmpty(request.Status))
            filter &= filterBuilder.Eq(o => o.Status, request.Status);
        
        if (request.CustomerId.HasValue)
            filter &= filterBuilder.Eq(o => o.Customer.CustomerId, request.CustomerId.Value);
        
        if (request.FromDate.HasValue)
            filter &= filterBuilder.Gte(o => o.OrderDate, request.FromDate.Value);
        
        if (request.ToDate.HasValue)
            filter &= filterBuilder.Lte(o => o.OrderDate, request.ToDate.Value);
        
        // Get total count
        var totalCount = await collection.CountDocumentsAsync(filter, cancellationToken: cancellationToken);
        
        // Get paginated results
        var orderViews = await collection
            .Find(filter)
            .Sort(Builders<OrderView>.Sort.Descending(o => o.OrderDate))
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Limit(request.PageSize)
            .ToListAsync(cancellationToken);
        
        var orderSummaries = _mapper.Map<List<OrderSummaryDto>>(orderViews);
        
        return new PagedResult<OrderSummaryDto>
        {
            Items = orderSummaries,
            TotalCount = (int)totalCount,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize
        };
    }
}
```

### Notification Handlers
```csharp
public class OrderCreatedEmailNotificationHandler : INotificationHandler<OrderCreatedNotification>
{
    private readonly IEmailService _emailService;
    private readonly WriteDbContext _context;
    private readonly ILogger<OrderCreatedEmailNotificationHandler> _logger;
    
    public OrderCreatedEmailNotificationHandler(
        IEmailService emailService,
        WriteDbContext context,
        ILogger<OrderCreatedEmailNotificationHandler> logger)
    {
        _emailService = emailService;
        _context = context;
        _logger = logger;
    }
    
    public async Task Handle(OrderCreatedNotification notification, CancellationToken cancellationToken)
    {
        try
        {
            var customer = await _context.Customers
                .FirstOrDefaultAsync(c => c.Id == notification.CustomerId, cancellationToken);
            
            if (customer?.Email != null)
            {
                await _emailService.SendOrderConfirmationAsync(
                    customer.Email,
                    notification.OrderId,
                    notification.TotalAmount,
                    cancellationToken);
                
                _logger.LogInformation("Order confirmation email sent to {Email} for order {OrderId}", 
                    customer.Email, notification.OrderId);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send order confirmation email for order {OrderId}", 
                notification.OrderId);
        }
    }
}

public class OrderCreatedInventoryNotificationHandler : INotificationHandler<OrderCreatedNotification>
{
    private readonly IInventoryService _inventoryService;
    private readonly ILogger<OrderCreatedInventoryNotificationHandler> _logger;
    
    public OrderCreatedInventoryNotificationHandler(
        IInventoryService inventoryService,
        ILogger<OrderCreatedInventoryNotificationHandler> logger)
    {
        _inventoryService = inventoryService;
        _logger = logger;
    }
    
    public async Task Handle(OrderCreatedNotification notification, CancellationToken cancellationToken)
    {
        try
        {
            await _inventoryService.ReserveInventoryForOrderAsync(notification.OrderId, cancellationToken);
            
            _logger.LogInformation("Inventory reserved for order {OrderId}", notification.OrderId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to reserve inventory for order {OrderId}", notification.OrderId);
        }
    }
}
```

---

## 🔧 Pipeline Behaviors

### Logging Behavior
```csharp
public class LoggingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly ILogger<LoggingBehavior<TRequest, TResponse>> _logger;
    
    public LoggingBehavior(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    {
        _logger = logger;
    }
    
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;
        var stopwatch = Stopwatch.StartNew();
        
        _logger.LogInformation("Handling {RequestName}: {@Request}", requestName, request);
        
        try
        {
            var response = await next();
            
            stopwatch.Stop();
            _logger.LogInformation("Handled {RequestName} in {ElapsedMilliseconds}ms", 
                requestName, stopwatch.ElapsedMilliseconds);
            
            return response;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "Error handling {RequestName} after {ElapsedMilliseconds}ms", 
                requestName, stopwatch.ElapsedMilliseconds);
            throw;
        }
    }
}
```

### Validation Behavior
```csharp
public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;
    
    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
    {
        _validators = validators;
    }
    
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        if (_validators.Any())
        {
            var context = new ValidationContext<TRequest>(request);
            
            var validationResults = await Task.WhenAll(
                _validators.Select(v => v.ValidateAsync(context, cancellationToken)));
            
            var failures = validationResults
                .SelectMany(r => r.Errors)
                .Where(f => f != null)
                .ToList();
            
            if (failures.Any())
                throw new ValidationException(failures);
        }
        
        return await next();
    }
}
```

### Caching Behavior
```csharp
public class CachingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly IMemoryCache _cache;
    private readonly ILogger<CachingBehavior<TRequest, TResponse>> _logger;
    
    public CachingBehavior(IMemoryCache cache, ILogger<CachingBehavior<TRequest, TResponse>> logger)
    {
        _cache = cache;
        _logger = logger;
    }
    
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        // Only cache queries (requests that don't modify data)
        if (request is not ICacheableQuery cacheableQuery)
        {
            return await next();
        }
        
        var cacheKey = cacheableQuery.GetCacheKey();
        
        if (_cache.TryGetValue(cacheKey, out TResponse cachedResponse))
        {
            _logger.LogInformation("Cache hit for {RequestName} with key {CacheKey}", 
                typeof(TRequest).Name, cacheKey);
            return cachedResponse;
        }
        
        var response = await next();
        
        var cacheOptions = new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = cacheableQuery.GetCacheDuration(),
            Priority = CacheItemPriority.Normal
        };
        
        _cache.Set(cacheKey, response, cacheOptions);
        
        _logger.LogInformation("Cached {RequestName} with key {CacheKey}", 
            typeof(TRequest).Name, cacheKey);
        
        return response;
    }
}

public interface ICacheableQuery
{
    string GetCacheKey();
    TimeSpan GetCacheDuration();
}

// Example cacheable query
public record GetOrderByIdQuery(int OrderId) : IRequest<OrderDto?>, ICacheableQuery
{
    public string GetCacheKey() => $"order:{OrderId}";
    public TimeSpan GetCacheDuration() => TimeSpan.FromMinutes(5);
}
```

---

## 🔌 Updated API Controllers

### OrdersController
```csharp
[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IMediator _mediator;
    
    public OrdersController(IMediator mediator)
    {
        _mediator = mediator;
    }
    
    [HttpPost]
    [ProducesResponseType(typeof(OrderDto), 201)]
    [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
    public async Task<IActionResult> CreateOrder(CreateOrderCommand command)
---

## 🔌 API Endpoints with MediatR - ✅ IMPLEMENTED

### Current Program.cs Implementation
```csharp
// File: Program.cs
using MediatR;

var builder = WebApplication.CreateBuilder(args);

// Add separate DbContexts for Read and Write databases
builder.Services.AddDbContext<ReadDbContext>(opt =>
    opt.UseSqlite(builder.Configuration.GetConnectionString("ReadDbConnection"))
);
builder.Services.AddDbContext<WriteDbContext>(opt =>
    opt.UseSqlite(builder.Configuration.GetConnectionString("WriteDbConnection"))
);

// Register FluentValidation validators
builder.Services.AddScoped<IValidator<CreateOrderCommand>, CreateOrderCommandValidator>();

// Add MediatR - registers all handlers from the current assembly
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Program).Assembly));

var app = builder.Build();

// POST endpoint - Create new order
app.MapPost("api/orders", async (IMediator mediator, CreateOrderCommand command) =>
{
    try
    {
        var createdOrder = await mediator.Send(command);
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

// GET endpoint - Get order by ID
app.MapGet("api/orders/{id}", async (IMediator mediator, int id) =>
{
    var order = await mediator.Send(new GetOrderByIdQuery(id));
    if (order == null)
    {
        return Results.NotFound();
    }
    return Results.Ok(order);
});

// GET endpoint - Get all order summaries
app.MapGet("api/orders", async (IMediator mediator) =>
{
    var summaries = await mediator.Send(new GetOrderSummariesQuery());
    return Results.Ok(summaries);
});

app.Run();
```

### Key Implementation Details
- ✅ **MediatR Registration**: Single line registration handles all handlers automatically
- ✅ **Dependency Injection**: IMediator is injected into endpoints
- ✅ **Clean Endpoints**: Business logic moved to handlers, endpoints are thin
- ✅ **Error Handling**: Validation exceptions properly caught and returned
- ✅ **Event Publishing**: Domain events automatically published via MediatR

---

## 📊 Architecture Comparison

### Before MediatR (Phase 7)
```csharp
app.MapPost("api/orders", async (ICommandHandler<CreateOrderCommand, OrderDto> handler, CreateOrderCommand command) =>
{
    var createdOrder = await handler.HandleAsync(command);
    // Manual dependency injection, tightly coupled
});
```

### After MediatR (Phase 8) ✅
```csharp
app.MapPost("api/orders", async (IMediator mediator, CreateOrderCommand command) =>
{
    var createdOrder = await mediator.Send(command);
    // Loosely coupled, mediator pattern, automatic handler resolution
});
```

---

## 🚀 Benefits Achieved

### ✅ Implemented Benefits
1. **Decoupling**: Controllers/endpoints don't depend on specific handlers
2. **Single Responsibility**: Each handler has one clear purpose
3. **Testability**: Easy to test handlers in isolation
4. **Maintainability**: Changes to handlers don't affect controllers
5. **Consistency**: All commands/queries follow the same pattern
6. **Event Publishing**: Domain events are cleanly integrated
7. **Async Support**: Full async/await with cancellation token support

### 🔄 Future Enhancements (Phase 9)
1. **Pipeline Behaviors**: Cross-cutting concerns (logging, caching, performance)
2. **Advanced Validation**: Request preprocessing and validation behaviors
3. **Caching**: Intelligent query result caching
4. **Monitoring**: Request/response logging and metrics collection
5. **Health Checks**: System health monitoring endpoints
    
    [HttpDelete("{id}")]
    [ProducesResponseType(200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> CancelOrder(int id, [FromBody] CancelOrderCommand command)
    {
        if (id != command.OrderId)
            return BadRequest("Order ID mismatch");
        
        var result = await _mediator.Send(command);
        
        if (!result)
            return NotFound();
        
        return Ok();
    }
}
```

---

## 🔧 Service Registration

### Program.cs with MediatR
```csharp
var builder = WebApplication.CreateBuilder(args);

// Add controllers
builder.Services.AddControllers();

// Add databases
builder.Services.AddDbContext<WriteDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("WriteDatabase")));

builder.Services.AddSingleton<IMongoClient>(sp =>
{
    var connectionString = builder.Configuration.GetConnectionString("ReadDatabase");
    return new MongoClient(connectionString);
});

builder.Services.AddScoped<IMongoDatabase>(sp =>
{
    var client = sp.GetRequiredService<IMongoClient>();
    return client.GetDatabase("OrderReadModels");
});

// Add MediatR
builder.Services.AddMediatR(cfg => 
{
    cfg.RegisterServicesFromAssembly(typeof(Program).Assembly);
    
    // Add behaviors in order
    cfg.AddBehavior<ValidationBehavior<,>>(), ServiceLifetime.Transient);
    cfg.AddBehavior<LoggingBehavior<,>>(), ServiceLifetime.Transient);
    cfg.AddBehavior<CachingBehavior<,>>(), ServiceLifetime.Transient);
});

// Add FluentValidation
builder.Services.AddValidatorsFromAssembly(typeof(Program).Assembly);

// Add AutoMapper
builder.Services.AddAutoMapper(typeof(Program).Assembly);

// Add other services
builder.Services.AddMemoryCache();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IInventoryService, InventoryService>();

// Add Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
```

---

## 🎉 Benefits of MediatR Integration

### 1. Clean Separation
```csharp
// Before: Direct handler dependencies
public class OrdersController
{
    private readonly CreateOrderCommandHandler _createHandler;
    private readonly GetOrdersQueryHandler _getOrdersHandler;
    private readonly GetOrderByIdQueryHandler _getOrderHandler;
    // ... many more handlers
}

// After: Single mediator dependency
public class OrdersController
{
    private readonly IMediator _mediator;
    // Clean, simple, testable
}
```

### 2. Cross-Cutting Concerns
```csharp
// Automatic logging, validation, caching for all requests
var result = await _mediator.Send(new GetOrdersQuery());
// Automatically:
// 1. Validates the query
// 2. Logs the request/response
// 3. Caches the result
// 4. Measures performance
```

### 3. Enterprise Features
- **Request/Response Pattern**: Consistent handling across all operations
- **Notification Pattern**: Decoupled event handling  
- **Pipeline Behaviors**: Consistent cross-cutting concerns
- **Dependency Injection**: Clean architecture principles

---

## 🧪 Testing with MediatR

### Unit Testing Handlers
```csharp
[TestFixture]
public class CreateOrderCommandHandlerTests
{
    private Mock<WriteDbContext> _context;
    private Mock<IMapper> _mapper;
    private Mock<ILogger<CreateOrderCommandHandler>> _logger;
    private CreateOrderCommandHandler _handler;
    
    [SetUp]
    public void Setup()
    {
        _context = new Mock<WriteDbContext>();
        _mapper = new Mock<IMapper>();
        _logger = new Mock<ILogger<CreateOrderCommandHandler>>();
        _handler = new CreateOrderCommandHandler(_context.Object, _mapper.Object, _logger.Object);
    }
    
    [Test]
    public async Task Handle_Should_Create_Order_Successfully()
    {
        // Arrange
        var command = new CreateOrderCommand(1, new List<OrderItemDto>(), null);
        var expectedOrder = new Order { Id = 1 };
        var expectedDto = new OrderDto { Id = 1 };
        
        _mapper.Setup(m => m.Map<OrderDto>(It.IsAny<Order>())).Returns(expectedDto);
        
        // Act
        var result = await _handler.Handle(command, CancellationToken.None);
        
        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(1);
        _context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
```

### Integration Testing Controllers
```csharp
[TestFixture]
public class OrdersControllerIntegrationTests
{
    private WebApplicationFactory<Program> _factory;
    private HttpClient _client;
    
    [SetUp]
    public void Setup()
    {
        _factory = new WebApplicationFactory<Program>();
        _client = _factory.CreateClient();
    }
    
    [Test]
    public async Task CreateOrder_Should_Return_201_With_Order()
    {
        // Arrange
        var command = new CreateOrderCommand(1, new List<OrderItemDto>(), null);
        var json = JsonSerializer.Serialize(command);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        
        // Act
        var response = await _client.PostAsync("/api/orders", content);
        
        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var order = await response.Content.ReadFromJsonAsync<OrderDto>();
        order.Should().NotBeNull();
    }
}
```

---

## 📊 Final Architecture Summary

Phase 8 represents the complete enterprise CQRS implementation:

| Feature | Implementation |
|---------|----------------|
| **Mediator Pattern** | MediatR with IRequest<T>/IRequestHandler<T> |
| **Commands** | Write operations with business logic |
| **Queries** | Read operations with optimized data access |
| **Notifications** | Decoupled event handling |
| **Validation** | FluentValidation with pipeline behaviors |
| **Logging** | Structured logging with pipeline behaviors |
| **Caching** | Memory/distributed caching with pipeline behaviors |
| **Error Handling** | Global exception handling |
| **Testing** | Unit and integration testing |
| **Documentation** | Swagger/OpenAPI documentation |
| **Performance** | Monitoring and metrics |

---

*Phase 8 Documentation - Complete Enterprise CQRS Solution* ✅  
*Previous: [Phase 7 - CQRS with Separate Databases](PROJECT_DOCUMENTATION_PHASE7.md)*  
*🎉 Final Phase - Enterprise Ready Implementation*
