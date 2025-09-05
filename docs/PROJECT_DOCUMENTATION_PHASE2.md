# OrderAPI - Phase 2 Documentation
## Simple CQRS Implementation ✅ CURRENT PHASE

**Version**: v0.2.0-phase2  
**Date**: September 4, 2025  
**Status**: ✅ Implemented and Active  

---

## 📋 Table of Contents
1. [Phase 2 Overview](#phase-2-overview)
2. [CQRS Architecture](#cqrs-architecture)
3. [Implementation Details](#implementation-details)
4. [Code Walkthrough](#code-walkthrough)
5. [Handler Pattern](#handler-pattern)
6. [API Integration](#api-integration)
7. [Benefits Achieved](#benefits-achieved)
8. [Next Phase Preview](#next-phase-preview)

---

## 🎯 Phase 2 Overview

### What is Phase 2?
Phase 2 introduces the CQRS (Command Query Responsibility Segregation) pattern while maintaining the simplicity of Minimal APIs. This represents the foundational implementation of CQRS with clear separation between commands (write operations) and queries (read operations).

### Key Improvements from Phase 1
- ✅ **Separation of Concerns**: Commands and queries are now separate
- ✅ **Handler Pattern**: Business logic moved to dedicated handlers  
- ✅ **Better Testability**: Handlers can be tested independently
- ✅ **Scalability Foundation**: Architecture ready for future enhancements
- ✅ **Maintainability**: Changes to business logic don't affect API layer

### CQRS Principles Applied
1. **Command Query Separation**: Write and read operations use different models
2. **Single Responsibility**: Each handler has one specific purpose
3. **Explicit Intent**: Commands and queries clearly express their purpose

---

## 🏗️ CQRS Architecture

```
┌─────────────────┐    ┌──────────────────┐    ┌─────────────────┐    ┌─────────────────┐
│   HTTP Client   │    │   Minimal API    │    │    Handlers     │    │   SQLite DB     │
│                 │    │                  │    │                 │    │                 │
│ CreateOrderCmd  │───▶│  MapPost()       │───▶│ CreateOrderCmd  │───▶│   Orders Table  │
│                 │    │                  │    │    Handler      │    │                 │
│                 │    │                  │    │                 │    │                 │
│ GET /orders/id  │───▶│  MapGet()        │───▶│ GetOrderByIdQ   │───▶│                 │
│                 │    │                  │    │    Handler      │    │                 │
│                 │    │                  │    │                 │    │                 │
└─────────────────┘    └──────────────────┘    └─────────────────┘    └─────────────────┘

Commands (Write):     CreateOrderCommand ──▶ CreateOrderCommandHandler
Queries (Read):       GetOrderByIdQuery ──▶ GetOrderByIdQueryHandler
```

### CQRS Flow Description
1. **Command Flow**: HTTP Request → Command Object → Command Handler → Database
2. **Query Flow**: HTTP Request → Query Object → Query Handler → Database
3. **Separation**: Different paths for reads and writes
4. **Handlers**: Contain all business logic for their specific operation

---

## 💻 Implementation Details

### Current Project Structure
```
OrderAPI/
├── 📁 Commands/             # Write operations
│   └── CreateOrderCommand.cs
├── 📁 Queries/              # Read operations  
│   └── GetOrderByIdQuery.cs
├── 📁 Handlers/             # Business logic
│   ├── CreateOrderCommandHandler.cs
│   └── GetOrderByIdQueryHandler.cs
├── 📁 Data/
│   └── AppDbContext.cs
├── 📁 Models/
│   └── Order.cs
├── 📁 Migrations/
├── Program.cs               # CQRS integrated endpoints
└── ...
```

### Commands and Queries

**CreateOrderCommand.cs**
```csharp
public record CreateOrderCommand(string FirstName, string LastName, string Status, decimal TotalCost);
```

**GetOrderByIdQuery.cs**
```csharp
public record GetOrderByIdQuery(int OrderId);
```

**Why Records?**
- **Immutability**: Commands and queries shouldn't change after creation
- **Value Equality**: Easy comparison and testing
- **Concise Syntax**: Less boilerplate code
- **Modern C#**: Following current best practices

---

## 🔧 Handler Pattern

### Command Handler
**CreateOrderCommandHandler.cs**
```csharp
public class CreateOrderCommandHandler
{
    public static async Task<Order> Handle(CreateOrderCommand command, AppDbContext context)
    {
        var order = new Order
        {
            FirstName = command.FirstName,
            LastName = command.LastName,
            Status = command.Status,
            TotalCost = command.TotalCost,
            CreatedAt = DateTime.Now
        };

        await context.Orders.AddAsync(order);
        await context.SaveChangesAsync();

        return order;
    }
}
```

### Query Handler
**GetOrderByIdQueryHandler.cs**
```csharp
public class GetOrderByIdQueryHandler
{
    public static async Task<Order?> Handle(GetOrderByIdQuery query, AppDbContext context)
    {
        return await context.Orders.FirstOrDefaultAsync(o => o.Id == query.OrderId);
    }
}
```

### Handler Design Decisions

**Why Static Methods?**
- ✅ **No State**: Handlers don't need to maintain instance state
- ✅ **Performance**: No object allocation overhead
- ✅ **Simplicity**: Easier for beginners to understand
- ✅ **Thread Safe**: Static methods are inherently thread-safe

**Why Async/Await?**
- ✅ **I/O Bound Operations**: Database calls are I/O intensive
- ✅ **Scalability**: Doesn't block threads while waiting
- ✅ **Modern .NET**: Standard practice for data access

---

## 🔌 API Integration

### Updated Program.cs
```csharp
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlite(builder.Configuration.GetConnectionString("BaseConnection"))
);

var app = builder.Build();

// CQRS-integrated endpoints
app.MapPost("api/orders", async (AppDbContext context, CreateOrderCommand command) =>
{
    var createdOrder = await CreateOrderCommandHandler.Handle(command, context);
    
    if (createdOrder == null)
    {
        return Results.BadRequest();
    }
    return Results.Created($"/api/orders/{createdOrder.Id}", createdOrder);
});

app.MapGet("api/orders/{id}", async (AppDbContext context, int id) =>
{
    var order = await GetOrderByIdQueryHandler.Handle(new GetOrderByIdQuery(id), context);
    return order == null ? Results.NotFound() : Results.Ok(order);
});

app.Run();
```

### Key Changes from Phase 1
1. **Command Parameter**: POST endpoint now accepts `CreateOrderCommand` instead of `Order`
2. **Handler Invocation**: Both endpoints call their respective handlers
3. **Query Creation**: GET endpoint creates `GetOrderByIdQuery` object
4. **Error Handling**: Added null checking for created orders

---

## 🔌 API Endpoints

### Create Order (Command)
- **Method**: `POST`
- **Path**: `/api/orders`
- **Body**: CreateOrderCommand JSON
- **Handler**: `CreateOrderCommandHandler.Handle()`
- **Response**: `201 Created` or `400 Bad Request`

**Example Request:**
```json
{
    "firstName": "John",
    "lastName": "Doe", 
    "status": "Pending",
    "totalCost": 99.99
}
```

### Get Order by ID (Query)
- **Method**: `GET`
- **Path**: `/api/orders/{id}`
- **Handler**: `GetOrderByIdQueryHandler.Handle()`
- **Response**: `200 OK` or `404 Not Found`

---

## 🎉 Benefits Achieved

### 1. Separation of Concerns
```csharp
// Before: Mixed concerns
app.MapPost("api/orders", async (AppDbContext context, Order order) =>
{
    // API logic + Business logic + Data access mixed
    await context.Orders.AddAsync(order);
    await context.SaveChangesAsync();
    return Results.Created($"/api/orders/{order.Id}", order);
});

// After: Clear separation
app.MapPost("api/orders", async (AppDbContext context, CreateOrderCommand command) =>
{
    // API layer only handles HTTP concerns
    var createdOrder = await CreateOrderCommandHandler.Handle(command, context);
    return Results.Created($"/api/orders/{createdOrder.Id}", createdOrder);
});
```

### 2. Testability
```csharp
// Handlers can be tested independently
[Test]
public async Task CreateOrderCommandHandler_Should_Create_Order()
{
    // Arrange
    var command = new CreateOrderCommand("John", "Doe", "Pending", 99.99m);
    var context = CreateInMemoryContext();
    
    // Act
    var result = await CreateOrderCommandHandler.Handle(command, context);
    
    // Assert
    Assert.That(result.FirstName, Is.EqualTo("John"));
    Assert.That(result.Status, Is.EqualTo("Pending"));
}
```

### 3. Maintainability
- **Business Logic Location**: All in handlers, not scattered across API
- **Single Responsibility**: Each handler has one specific purpose
- **Easy to Modify**: Change business rules without touching API layer

### 4. Scalability Foundation  
- **Ready for Validation**: Can easily add validation before handlers
- **Ready for Events**: Can emit events after successful operations
- **Ready for Caching**: Can add caching to query handlers

---

## 🧪 Testing the Implementation

### Manual Testing Commands
```bash
# Test Create Order (Command)
curl -X POST http://localhost:5000/api/orders \
  -H "Content-Type: application/json" \
  -d '{
    "firstName": "John",
    "lastName": "Doe", 
    "status": "Pending",
    "totalCost": 99.99
  }'

# Test Get Order (Query)
curl http://localhost:5000/api/orders/1
```

### Expected Responses
**Create Order Response (201 Created):**
```json
{
    "id": 1,
    "firstName": "John",
    "lastName": "Doe",
    "status": "Pending", 
    "createdAt": "2025-09-04T14:30:00.000Z",
    "totalCost": 99.99
}
```

**Get Order Response (200 OK):**
```json
{
    "id": 1,
    "firstName": "John",
    "lastName": "Doe",
    "status": "Pending",
    "createdAt": "2025-09-04T14:30:00.000Z", 
    "totalCost": 99.99
}
```

---

## 🚀 Next Phase Preview

### Moving to Phase 3: CQRS with DTOs
Phase 3 introduces Data Transfer Objects (DTOs) to separate API contracts from domain models:

**What Changes:**
- Input/Output DTOs for API endpoints
- Mapping between DTOs and Commands/Queries
- Versioning support for API contracts

**Benefits:**
- **API Stability**: Changes to domain models don't break API contracts
- **Versioning**: Support multiple API versions
- **Security**: Control what data is exposed

**Code Preview:**
```csharp
// Phase 2 (Current) - Direct command usage
app.MapPost("api/orders", async (AppDbContext context, CreateOrderCommand command) => {...});

// Phase 3 (Next) - DTO mapping
app.MapPost("api/orders", async (AppDbContext context, CreateOrderDto dto) =>
{
    var command = new CreateOrderCommand(dto.FirstName, dto.LastName, dto.Status, dto.TotalCost);
    var order = await CreateOrderCommandHandler.Handle(command, context);
    return Results.Created($"/api/orders/{order.Id}", order.ToDto());
});
```

---

## ✅ Phase 2 Completion Checklist

- [x] Commands and Queries created
- [x] Handler classes implemented  
- [x] API endpoints integrated with handlers
- [x] CQRS flow working end-to-end
- [x] Basic error handling added
- [x] Manual testing completed
- [x] Documentation updated

---

## 🎓 Key Learning Outcomes

After Phase 2, developers understand:
1. **CQRS Fundamentals**: Command and Query separation
2. **Handler Pattern**: Organizing business logic  
3. **Record Types**: Modern C# immutable data structures
4. **Async Patterns**: Proper async/await usage
5. **Separation of Concerns**: API vs Business Logic layers

---

## 📚 Phase 2 Resources

### CQRS Learning
- [Martin Fowler on CQRS](https://martinfowler.com/bliki/CQRS.html)
- [Microsoft CQRS Pattern](https://docs.microsoft.com/en-us/azure/architecture/patterns/cqrs)

### Handler Pattern
- [Command Pattern in C#](https://refactoring.guru/design-patterns/command/csharp/example)
- [Query Object Pattern](https://martinfowler.com/eaaCatalog/queryObject.html)

### C# Records
- [Records in C# 9](https://docs.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-9#record-types)

---

## 🔧 Development Notes

### Current Limitations
- No input validation
- Basic error handling
- Static handler methods (could use DI)
- Direct entity exposure in API

### Recommended Next Steps
1. Add input validation using FluentValidation
2. Implement proper error handling and responses  
3. Consider dependency injection for handlers
4. Add comprehensive unit tests

---

*Phase 2 Documentation - CQRS Foundation Complete* ✅  
*Previous: [Phase 1 - Basic Minimal API](PROJECT_DOCUMENTATION_PHASE1.md)*  
*Next: [Phase 3 - CQRS with DTOs](PROJECT_DOCUMENTATION_PHASE3.md)*
