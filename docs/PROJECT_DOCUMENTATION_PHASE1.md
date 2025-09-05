# OrderAPI - Phase 1 Documentation
## Basic Minimal API with CRUD (No CQRS)

**Version**: v0.1.0-phase1  
**Date**: September 4, 2025  
**Status**: Foundational Phase  

---

## 📋 Table of Contents
1. [Phase 1 Overview](#phase-1-overview)
2. [Architecture](#architecture)
3. [Implementation](#implementation)
4. [Project Structure](#project-structure)
5. [API Endpoints](#api-endpoints)
6. [Database](#database)
7. [Next Phase Preview](#next-phase-preview)

---

## 🎯 Phase 1 Overview

### What is Phase 1?
Phase 1 represents the most basic implementation of an Order API using ASP.NET Core Minimal APIs with direct database access through Entity Framework Core.

### Characteristics
- **Simple CRUD Operations**: Basic Create, Read operations
- **Direct Database Access**: Controllers directly interact with DbContext
- **Minimal Boilerplate**: Using Minimal APIs for reduced code
- **Single Layer Architecture**: No separation between API and data access layers
- **SQLite Database**: Lightweight database for development

### When to Use This Phase?
- **Prototyping**: Quick proof of concepts
- **Small Applications**: Simple CRUD requirements
- **Learning**: Understanding basics before advanced patterns
- **Tight Deadlines**: When rapid development is priority

---

## 🏗️ Architecture

```
┌─────────────────┐    ┌──────────────────┐    ┌─────────────────┐
│   HTTP Client   │    │   Minimal API    │    │   SQLite DB     │
│                 │    │                  │    │                 │
│  POST /orders   │───▶│  MapPost()       │───▶│   Orders Table  │
│  GET /orders/id │───▶│  MapGet()        │───▶│                 │
│                 │    │                  │    │                 │
│                 │    │ Direct DbContext │    │                 │
│                 │    │ EF Core Queries  │    │                 │
└─────────────────┘    └──────────────────┘    └─────────────────┘
```

### Flow Description
1. **HTTP Request**: Client sends HTTP request to API endpoint
2. **Minimal API**: Route handler processes request directly
3. **Entity Framework**: Direct DbContext operations
4. **Database**: SQLite stores and retrieves data
5. **HTTP Response**: Direct return of results

---

## 💻 Implementation

### Program.cs (Phase 1 Implementation)
```csharp
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Service registration
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlite(builder.Configuration.GetConnectionString("BaseConnection"))
);

var app = builder.Build();

// Direct CRUD endpoints
app.MapPost("api/orders", async (AppDbContext context, Order order) =>
{
    await context.Orders.AddAsync(order);
    await context.SaveChangesAsync();
    return Results.Created($"/api/orders/{order.Id}", order);
});

app.MapGet("api/orders/{id}", async (AppDbContext context, int id) =>
{
    var order = await context.Orders.FirstOrDefaultAsync(o => o.Id == id);
    if(order == null)
    {
        return Results.NotFound();
    }
    return Results.Ok(order);
});

app.Run();
```

### Key Implementation Details
- **Direct Entity Usage**: API endpoints work directly with `Order` entity
- **Inline Logic**: Business logic embedded in route handlers
- **No Abstraction**: Direct DbContext injection into endpoints
- **Simple Error Handling**: Basic null checks and HTTP responses

---

## 📁 Project Structure

```
OrderAPI/
├── 📁 Data/
│   └── AppDbContext.cs          # EF Core context
├── 📁 Models/
│   └── Order.cs                 # Domain entity
├── 📁 Migrations/
│   └── InitialMigration.cs      # Database schema
├── Program.cs                   # API endpoints + startup
├── OrderAPI.csproj             # Dependencies
└── appsettings.json            # Configuration
```

### Core Files

**Order.cs**
```csharp
public class Order
{
    public int Id { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public decimal TotalCost { get; set; }
}
```

**AppDbContext.cs**
```csharp
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    
    public DbSet<Order> Orders { get; set; } = null!;
}
```

---

## 🔌 API Endpoints

### Create Order
- **Method**: `POST`
- **Path**: `/api/orders`
- **Body**: Order JSON object
- **Response**: `201 Created` with order and location header

**Example Request:**
```json
{
    "firstName": "John",
    "lastName": "Doe",
    "status": "Pending",
    "totalCost": 99.99
}
```

**Example Response:**
```json
{
    "id": 1,
    "firstName": "John",
    "lastName": "Doe",
    "status": "Pending",
    "createdAt": "2025-09-04T10:30:00",
    "totalCost": 99.99
}
```

### Get Order by ID
- **Method**: `GET`
- **Path**: `/api/orders/{id}`
- **Response**: `200 OK` with order or `404 Not Found`

---

## 🗄️ Database

### Configuration
- **Type**: SQLite
- **File**: `NoCQRS.db`
- **Connection**: `"Data Source=NoCQRS.db"`

### Schema
```sql
CREATE TABLE Orders (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    FirstName TEXT NOT NULL,
    LastName TEXT NOT NULL,
    Status TEXT NOT NULL,
    CreatedAt TEXT NOT NULL,
    TotalCost TEXT NOT NULL
);
```

---

## ✅ Advantages of Phase 1

1. **Simplicity**: Minimal code, easy to understand
2. **Speed**: Rapid development and prototyping
3. **Direct**: No abstraction layers to learn
4. **Debugging**: Easy to trace issues
5. **Small Footprint**: Minimal dependencies

## ❌ Limitations of Phase 1

1. **No Separation**: Business logic mixed with API concerns
2. **Hard to Test**: Difficult to unit test business logic
3. **Scalability**: Not suitable for complex applications
4. **Maintenance**: Changes require touching API layer
5. **Flexibility**: Hard to modify business rules independently

---

## 🚀 Next Phase Preview

### Moving to Phase 2: Simple CQRS
Phase 2 introduces the CQRS pattern while maintaining simplicity:

**What Changes:**
- Commands and Queries separation
- Handler classes for business logic
- Better separation of concerns

**Benefits:**
- More testable code
- Clearer business logic organization
- Foundation for advanced patterns

**Code Preview:**
```csharp
// Phase 1 (Current)
app.MapPost("api/orders", async (AppDbContext context, Order order) =>
{
    await context.Orders.AddAsync(order);
    await context.SaveChangesAsync();
    return Results.Created($"/api/orders/{order.Id}", order);
});

// Phase 2 (Next)
app.MapPost("api/orders", async (AppDbContext context, CreateOrderCommand command) =>
{
    var order = await CreateOrderCommandHandler.Handle(command, context);
    return Results.Created($"/api/orders/{order.Id}", order);
});
```

---

## 🎓 Learning Objectives

After completing Phase 1, developers should understand:
1. **Minimal APIs**: How to create simple HTTP endpoints
2. **Entity Framework**: Basic CRUD operations with EF Core
3. **HTTP Responses**: Proper status codes and responses
4. **Database Migrations**: Creating and applying schema changes
5. **Configuration**: Connection strings and app settings

---

## 🔧 Development Commands

```bash
# Run the application
dotnet run

# Create migration
dotnet ef migrations add InitialMigration

# Update database
dotnet ef database update

# Test endpoints
curl -X POST http://localhost:5000/api/orders \
  -H "Content-Type: application/json" \
  -d '{"firstName":"John","lastName":"Doe","status":"Pending","totalCost":99.99}'

curl http://localhost:5000/api/orders/1
```

---

## 📚 Phase 1 Resources

### Essential Reading
- [ASP.NET Core Minimal APIs](https://docs.microsoft.com/en-us/aspnet/core/fundamentals/minimal-apis)
- [Entity Framework Core Getting Started](https://docs.microsoft.com/en-us/ef/core/get-started/)
- [HTTP Status Codes](https://developer.mozilla.org/en-US/docs/Web/HTTP/Status)

### Next Steps
- Understand CQRS principles
- Learn about separation of concerns
- Practice with handler patterns

---

*Phase 1 Documentation - Simple and Direct Approach*  
*Next: [Phase 2 - Simple CQRS Implementation](PROJECT_DOCUMENTATION_PHASE2.md)*
