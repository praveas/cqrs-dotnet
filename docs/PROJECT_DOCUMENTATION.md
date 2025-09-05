# OrderAPI - CQRS Project Documentation

## 📋 Table of Contents
1. [Latest Updates & Achievements](#latest-updates--achievements)
2. [Project Overview](#project-overview)
3. [Getting Started](#getting-started)
4. [Project Structure](#project-structure)
5. [Architecture Pattern - CQRS](#architecture-pattern---cqrs)
6. [Core Components](#core-components)
7. [Database Setup](#database-setup)
8. [API Endpoints](#api-endpoints)
9. [Code Walkthrough](#code-walkthrough)
10. [Development Notes](#development-notes)
11. [Next Steps & Future Improvements](#next-steps--future-improvements)

---

## 🎉 Latest Updates & Achievements

### ✅ Complete CRUD + MediatR Enterprise Integration (September 5, 2025)

**Major Achievement**: Successfully implemented complete CRUD operations with enterprise-grade CQRS using MediatR!

#### What Was Accomplished:
1. **Full CRUD Operations**: Create, Read, Update, Delete with complete event synchronization
2. **MediatR Integration**: All operations use industry-standard MediatR mediator pattern
3. **Event-Driven Architecture**: Each operation publishes domain events for database synchronization
4. **Comprehensive Validation**: FluentValidation rules for all operations
5. **Separate Database Optimization**: Write operations use WriteDbContext, Read operations use ReadDbContext
6. **Clean API Design**: RESTful endpoints with proper HTTP status codes

#### Complete API Surface:

**CRUD Operations Implemented:** ✅
```csharp
// CREATE - POST /api/orders
app.MapPost("api/orders", async (IMediator mediator, CreateOrderCommand command) =>
{
    var createdOrder = await mediator.Send(command);
    return Results.Created($"/api/orders/{createdOrder.Id}", createdOrder);
});

// READ - GET /api/orders/{id}
app.MapGet("api/orders/{id}", async (IMediator mediator, int id) =>
{
    var order = await mediator.Send(new GetOrderByIdQuery(id));
    return order == null ? Results.NotFound() : Results.Ok(order);
});

// READ ALL - GET /api/orders
app.MapGet("api/orders", async (IMediator mediator) =>
{
    var summaries = await mediator.Send(new GetOrderSummariesQuery());
    return Results.Ok(summaries);
});

// UPDATE - PUT /api/orders/{id}
app.MapPut("api/orders/{id}", async (IMediator mediator, int id, UpdateOrderDto dto) =>
{
    var command = dto.ToCommand(id);
    var updatedOrder = await mediator.Send(command);
    return updatedOrder == null ? Results.NotFound() : Results.Ok(updatedOrder);
});

// DELETE - DELETE /api/orders/{id}
app.MapDelete("api/orders/{id}", async (IMediator mediator, int id) =>
{
    var result = await mediator.Send(new DeleteOrderCommand(id));
    return result ? Results.NoContent() : Results.NotFound();
});
```

#### Technical Implementations:
- ✅ **Commands**: `CreateOrderCommand`, `UpdateOrderCommand`, `DeleteOrderCommand : IRequest<T>`
- ✅ **Queries**: `GetOrderByIdQuery`, `GetOrderSummariesQuery : IRequest<T>`
- ✅ **Events**: `OrderCreatedEvent`, `OrderUpdatedEvent`, `OrderDeletedEvent : INotification`
- ✅ **Handlers**: All implement IRequestHandler and INotificationHandler patterns
- ✅ **Validation**: Comprehensive FluentValidation rules for all operations
- ✅ **Event Synchronization**: Automatic read/write database sync via MediatR notifications
    return Results.Created($"/api/orders/{createdOrder.Id}", createdOrder);
});
```

#### Benefits Achieved:
- ✅ **Separation of Concerns**: Commands and queries are now properly separated
- ✅ **Business Logic Encapsulation**: All order creation/retrieval logic is in handlers
- ✅ **Maintainability**: Easier to modify business rules without touching API layer
- ✅ **Testability**: Handlers can be unit tested independently
- ✅ **Scalability**: Foundation for future enhancements like caching, validation, etc.

---

## 🎯 Project Overview

This is a **CQRS (Command Query Responsibility Segregation)** based Order Management API built with .NET 9.0. The project demonstrates the separation of read and write operations, making the application more maintainable and scalable.

### What is CQRS?
CQRS stands for **Command Query Responsibility Segregation**. It's an architectural pattern that separates:
- **Commands**: Operations that change data (Create, Update, Delete)
- **Queries**: Operations that read data (Get, Search)

### Why Use CQRS?
- **Separation of Concerns**: Different models for reading and writing
- **Scalability**: Can optimize read and write operations independently
- **Maintainability**: Easier to understand and modify specific operations
- **Performance**: Can use different databases for reads and writes if needed

---

## 🚀 Getting Started

### Prerequisites
- .NET 9.0 SDK
- VS Code or Visual Studio
- SQLite (comes with the project)

### Technologies Used
- **Framework**: ASP.NET Core 9.0
- **Database**: SQLite with Entity Framework Core
- **ORM**: Entity Framework Core 9.0.8
- **Architecture**: CQRS Pattern

### Running the Project
```bash
cd "/Users/darkvedor/Projects/dotnet projects/cqrs_project/OrderAPI"
dotnet restore
dotnet run
```

---

## 📁 Project Structure

```
OrderAPI/
├── 📁 Commands/             # Command objects (Write operations)
│   └── CreateOrderCommand.cs
├── 📁 Controllers/          # API Controllers (currently unused - using minimal APIs)
├── 📁 Data/                 # Database context and configurations
│   └── AppDbContext.cs
├── 📁 Handlers/             # Business logic handlers
│   ├── CreateOrderCommandHandler.cs
│   └── GetOrderByIdQueryHandler.cs
├── 📁 Migrations/           # Entity Framework migrations
│   ├── 20250904044456_InitialMigration.cs
│   └── AppDbContextModelSnapshot.cs
├── 📁 Models/               # Data models/entities
│   └── Order.cs
├── 📁 Properties/           # Launch settings
├── 📁 Queries/              # Query objects (Read operations)
│   └── GetOrderByIdQuery.cs
├── Program.cs               # Application entry point
├── OrderAPI.csproj          # Project configuration
├── appsettings.json         # Configuration settings
└── NoCQRS.db               # SQLite database file
```

---

## 🏗️ Architecture Pattern - CQRS

### Traditional Approach vs CQRS

**Traditional Approach:**
```
Controller → Service → Repository → Database
(Same path for both reads and writes)
```

**CQRS Approach:**
```
Commands (Write): Controller → Command → CommandHandler → Database
Queries (Read):   Controller → Query → QueryHandler → Database
```

### Current Implementation Status

#### ✅ Implemented
- Basic CQRS structure with Commands and Queries
- Command and Query handlers
- Entity Framework with SQLite
- Minimal API endpoints
- Database migrations
- **✅ NEW: Handler integration with API endpoints**
- **✅ NEW: Proper CQRS flow from API to handlers**

#### 🔄 In Progress
- Setting up dependency injection for handlers (optional improvement)
- Adding validation and error handling

---

## 🧩 Core Components

### 1. Commands (Write Operations)

**CreateOrderCommand.cs**
```csharp
public record CreateOrderCommand(string FirstName, string LastName, string Status, decimal TotalCost);
```
- **Purpose**: Represents a request to create a new order
- **Pattern**: Uses C# `record` for immutability
- **Parameters**: Contains all required data to create an order

### 2. Queries (Read Operations)

**GetOrderByIdQuery.cs**
```csharp
public record GetOrderByIdQuery(int OrderId);
```
- **Purpose**: Represents a request to retrieve an order by ID
- **Pattern**: Simple query with single parameter

### 3. Handlers (Business Logic)

**CreateOrderCommandHandler.cs**
```csharp
public class CreateOrderCommandHandler
{
    public static async Task<Order> Handle(CreateOrderCommand command, AppDbContext context)
    {
        // Business logic for creating orders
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

### 4. Models/Entities

**Order.cs**
```csharp
public class Order
{
    public int Id { get; set; }                    // Primary key
    public required string FirstName { get; set; }  // Customer first name
    public required string LastName { get; set; }   // Customer last name  
    public required string Status { get; set; }     // Order status
    public DateTime CreatedAt { get; set; }         // Creation timestamp
    public decimal TotalCost { get; set; }          // Order total amount
}
```

### 5. Database Context

**AppDbContext.cs**
```csharp
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    
    public DbSet<Order> Orders { get; set; } = null!;
}
```

---

## 🗄️ Database Setup

### Configuration
- **Database**: SQLite (`NoCQRS.db`)
- **Connection String**: `"Data Source=NoCQRS.db"`
- **ORM**: Entity Framework Core

### Migration History
1. **InitialMigration** (2025-09-04): Created Orders table with all required fields

### Database Schema

**Orders Table:**
| Column    | Type     | Nullable | Description |
|-----------|----------|----------|-------------|
| Id        | INTEGER  | No       | Primary key (auto-increment) |
| FirstName | TEXT     | No       | Customer first name |
| LastName  | TEXT     | No       | Customer last name |
| Status    | TEXT     | No       | Order status |
| CreatedAt | TEXT     | No       | Creation timestamp |
| TotalCost | TEXT     | No       | Order total cost |

---

## 🔌 API Endpoints

### Complete CRUD API (Minimal API with MediatR)

#### 1. Create Order ✅
- **Endpoint**: `POST /api/orders`
- **Purpose**: Creates a new order using CQRS Command pattern
- **Request Body**: CreateOrderCommand object
- **Response**: `201 Created` with order details and location header
- **Handler**: Uses `CreateOrderCommandHandler` via MediatR
- **Event**: Publishes `OrderCreatedEvent` for database synchronization

#### 2. Get Order by ID ✅
- **Endpoint**: `GET /api/orders/{id}`
- **Purpose**: Retrieves an order by its ID using CQRS Query pattern
- **Parameters**: `id` (integer) - Order ID
- **Response**: 
  - `200 OK` with order details if found
  - `404 Not Found` if order doesn't exist
- **Handler**: Uses `GetOrderByIdQueryHandler` via MediatR (ReadDbContext)

#### 3. Get All Orders ✅
- **Endpoint**: `GET /api/orders`
- **Purpose**: Retrieves all order summaries using CQRS Query pattern
- **Response**: `200 OK` with array of order summaries
- **Handler**: Uses `GetOrderSummariesQueryHandler` via MediatR (ReadDbContext)

#### 4. Update Order ✅
- **Endpoint**: `PUT /api/orders/{id}`
- **Purpose**: Updates an existing order using CQRS Command pattern
- **Parameters**: `id` (integer) - Order ID
- **Request Body**: UpdateOrderDto object
- **Response**: 
  - `200 OK` with updated order details
  - `404 Not Found` if order doesn't exist
  - `400 Bad Request` if validation fails
- **Handler**: Uses `UpdateOrderCommandHandler` via MediatR
- **Event**: Publishes `OrderUpdatedEvent` for database synchronization

#### 5. Delete Order ✅
- **Endpoint**: `DELETE /api/orders/{id}`
- **Purpose**: Deletes an existing order using CQRS Command pattern
- **Parameters**: `id` (integer) - Order ID
- **Response**: 
  - `204 No Content` if successfully deleted
  - `404 Not Found` if order doesn't exist
  - `400 Bad Request` if validation fails
- **Handler**: Uses `DeleteOrderCommandHandler` via MediatR
- **Event**: Publishes `OrderDeletedEvent` for database synchronization
- **Handler**: Uses `GetOrderByIdQueryHandler.Handle()`

### Current Implementation (Program.cs) - ✅ Updated with CQRS Integration

```csharp
// Create Order endpoint - Now using Command Handler
app.MapPost("api/orders", async (AppDbContext context, CreateOrderCommand command) =>
{
    var createdOrder = await CreateOrderCommandHandler.Handle(command, context);
    
    if (createdOrder == null)
    {
        return Results.BadRequest();
    }
    return Results.Created($"/api/orders/{createdOrder.Id}", createdOrder);
});

// Get Order endpoint - Now using Query Handler
app.MapGet("api/orders/{id}", async (AppDbContext context, int id) =>
{
    var order = await GetOrderByIdQueryHandler.Handle(new GetOrderByIdQuery(id), context);
    return order == null ? Results.NotFound() : Results.Ok(order);
});
```

**🎉 Key Improvements Made:**
1. **Command Integration**: POST endpoint now accepts `CreateOrderCommand` instead of raw `Order`
2. **Handler Usage**: Both endpoints now properly use their respective handlers
3. **CQRS Flow**: Complete separation of command and query operations
4. **Error Handling**: Added null checking for created orders

---

## 👨‍💻 Code Walkthrough

### Program.cs Breakdown - ✅ Updated with CQRS Integration

```csharp
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 🔧 Service Configuration
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlite(builder.Configuration.GetConnectionString("BaseConnection"))
);

var app = builder.Build();

// 📝 API Endpoints - Now using CQRS Handlers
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

**Key Points:**
1. **Service Registration**: DbContext is registered with SQLite
2. **Minimal APIs**: Using `MapPost` and `MapGet` instead of controllers
3. **CQRS Integration**: Handlers are now properly integrated with endpoints
4. **Command Pattern**: POST endpoint accepts `CreateOrderCommand` object
5. **Query Pattern**: GET endpoint creates `GetOrderByIdQuery` and uses handler
6. **Error Handling**: Added null checking and appropriate HTTP responses

### Handler Pattern Explanation

**Why Static Methods?**
```csharp
public static async Task<Order> Handle(CreateOrderCommand command, AppDbContext context)
```
- **No State**: Handlers don't need to maintain instance state
- **Performance**: Slightly better performance (no object allocation)
- **Simplicity**: Easier to understand for beginners

**Why Async/Await?**
- **I/O Operations**: Database operations are I/O bound
- **Scalability**: Doesn't block threads while waiting for database
- **Best Practice**: Modern .NET applications should use async patterns

---

## 📝 Development Notes

## 📝 Development Notes

### Current State
- ✅ Basic CQRS structure implemented
- ✅ Entity Framework with SQLite working
- ✅ Minimal API endpoints functional
- ✅ Database migration completed
- ✅ **NEW: Handlers fully integrated with API endpoints**
- ✅ **NEW: Proper CQRS flow implemented**
- ✅ **NEW: Command and Query patterns working correctly**
- 🔄 Enhanced error handling could be added
- 🔄 Input validation for commands/queries
- 🔄 Dependency injection for handlers (optional improvement)

### Design Decisions

1. **Records for Commands/Queries**: 
   - Immutable by default
   - Concise syntax
   - Value equality semantics

2. **Static Handler Methods**:
   - Simple approach for learning
   - No dependency injection complexity initially

3. **SQLite Database**:
   - Lightweight for development
   - No external dependencies
   - Easy to reset and test

4. **Minimal APIs**:
   - Less boilerplate code
   - Modern .NET approach
   - Faster development

---

## 🚀 Next Steps & Future Improvements

### Immediate Tasks - ✅ COMPLETED
1. ✅ **Integrate Handlers with API**: Successfully replaced direct DbContext usage with handler calls
2. ✅ **CQRS Flow Implementation**: Proper command and query separation implemented

### Phase 1 Enhancements (Next Priority)
1. **Add Input Validation**: Validate CreateOrderCommand properties (required fields, ranges, etc.)
2. **Enhanced Error Handling**: Custom exception types and proper error responses
3. **Add Dependency Injection**: Set up proper DI for handlers (optional but recommended)
4. **API Documentation**: Add Swagger/OpenAPI documentation

### Phase 2 Enhancements
1. **MediatR Integration**: Use MediatR for better CQRS implementation
2. **Logging**: Add structured logging throughout the application
3. **Unit Tests**: Add comprehensive test coverage
4. **Authentication & Authorization**: Add JWT-based security

### Phase 3 Advanced Features
1. **Caching**: Implement caching for read operations
2. **Event Sourcing**: Consider event sourcing for complex scenarios
3. **Docker**: Containerize the application
4. **Different Read/Write Databases**: Separate databases for CQRS
5. **Health Checks**: Add health check endpoints

### Possible Enhancements
```csharp
// Future: Using MediatR
public async Task<IResult> CreateOrder([FromBody] CreateOrderCommand command)
{
    var result = await _mediator.Send(command);
    return Results.Created($"/api/orders/{result.Id}", result);
}

// Future: With validation
public class CreateOrderCommandValidator : AbstractValidator<CreateOrderCommand>
{
    public CreateOrderCommandValidator()
    {
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(50);
        RuleFor(x => x.TotalCost).GreaterThan(0);
    }
}
```

---

## 📚 Learning Resources

### CQRS Pattern
- [Microsoft CQRS Documentation](https://docs.microsoft.com/en-us/azure/architecture/patterns/cqrs)
- [Martin Fowler on CQRS](https://martinfowler.com/bliki/CQRS.html)

### Entity Framework Core
- [EF Core Documentation](https://docs.microsoft.com/en-us/ef/core/)
- [Code First Migrations](https://docs.microsoft.com/en-us/ef/core/managing-schemas/migrations/)

### Minimal APIs
- [Minimal APIs Overview](https://docs.microsoft.com/en-us/aspnet/core/fundamentals/minimal-apis)

---

## 🤝 Contributing

This project is in active development. When making changes:

1. **Follow CQRS Principles**: Keep commands and queries separate
2. **Update Documentation**: Update this file when adding new features
3. **Test Changes**: Ensure new code doesn't break existing functionality
4. **Use Async Patterns**: Maintain async/await throughout

---

## 📊 Project Status

**Current Version**: v0.2.0 (CQRS Integration Complete)
**Target Framework**: .NET 9.0
**Status**: 🎉 **Major Milestone Achieved - CQRS Fully Implemented**

### Completion Status
- [x] Project Setup (100%)
- [x] Basic CQRS Structure (100%)
- [x] Database Integration (100%)
- [x] Basic API Endpoints (100%)
- [x] Handler Integration (100%) ⭐ **NEWLY COMPLETED**
- [x] CQRS Flow Implementation (100%) ⭐ **NEWLY COMPLETED**
- [ ] Input Validation (0%)
- [ ] Enhanced Error Handling (20%) - Basic null checking added
- [ ] Dependency Injection Setup (0%)
- [ ] Testing (0%)
- [x] Documentation (90%) ⭐ **UPDATED**

---

*Last Updated: September 4, 2025 - CQRS Integration Complete*
*Next Review: When input validation and enhanced error handling are implemented*
