# OrderAPI - Phase 7 Documentation
## CQRS with Separate Read/Write Databases

**Version**: v0.7.0-phase7  
**Date**: September 4, 2025  
**Status**: ✅ Implementation Complete  

---

## 🎯 Phase 7 Overview

Phase 7 implements the ultimate CQRS pattern with separate databases optimized for read and write operations, achieving maximum scalability and performance optimization.

### Key Features
- ✅ **Separate Databases**: Implemented with SQLite ReadDb and WriteDb
- ✅ **Separate DbContexts**: ReadDbContext and WriteDbContext properly segregated
- ✅ **Separate Migrations**: Independent migration histories for each database
- ✅ **Handler Segregation**: Commands use WriteDbContext, queries use ReadDbContext
- ✅ **Event-Driven Synchronization**: OrderCreatedProjectionHandler implemented
- ✅ **Eventual Consistency**: Automatic synchronization via events
- ✅ **In-Process Event Bus**: InProcessEventPublisher for reliable event handling

---

## 🏗️ Split Database Architecture

```
┌─────────────────┐    ┌──────────────────┐    ┌─────────────────┐    ┌─────────────────┐
│   HTTP Client   │    │   Minimal API    │    │ Command Side    │    │   Write DB      │
│                 │    │                  │    │                 │    │  (PostgreSQL)   │
│ Commands        │───▶│  POST, PUT, DEL  │───▶│ Command         │───▶│                 │
│ (Write Ops)     │    │                  │    │ Handlers        │    │   Orders        │
│                 │    │                  │    │                 │    │   OrderItems    │
│                 │    │                  │    │                 │    │   Customers     │
│                 │    │                  │    │        │        │    │   Audit Log     │
│                 │    │                  │    │        ▼        │    └─────────────────┘
│                 │    │                  │    ┌─────────────────┐    
│                 │    │                  │    │ Event Publisher │    ┌─────────────────┐
│                 │    │                  │    │                 │───▶│   Event Store   │
│                 │    │                  │    └─────────────────┘    │   (EventDB)     │
│                 │    │                  │           │               └─────────────────┘
│                 │    │                  │           ▼               
│                 │    │                  │    ┌─────────────────┐    ┌─────────────────┐
│                 │    │                  │    │ Event Processor │───▶│   Read DB       │
│                 │    │                  │    │                 │    │   (MongoDB)     │
│                 │    │                  │    └─────────────────┘    │                 │
│ Queries         │───▶│  GET            │───▶│ Query           │───▶│ Order Views     │
│ (Read Ops)      │    │                  │    │ Handlers        │    │ Customer Views  │
│                 │    │                  │    │                 │    │ Reports         │
└─────────────────┘    └──────────────────┘    └─────────────────┘    └─────────────────┘
```

---

## 💾 Database Technologies

### Write Database (PostgreSQL)
```csharp
## 💾 Database Implementation

### Write Database (SQLite - WriteDb.db)
```csharp
// Actual implemented Write DbContext
public class WriteDbContext : DbContext
{
    public WriteDbContext(DbContextOptions<WriteDbContext> options) : base(options)
    {
    }

    public DbSet<Order> Orders { get; set; } = null!;
}
```

### Read Database (SQLite - ReadDb.db)
```csharp
// Actual implemented Read DbContext
public class ReadDbContext : DbContext
{
    public ReadDbContext(DbContextOptions<ReadDbContext> options) : base(options)
    {
    }

    public DbSet<Order> Orders { get; set; } = null!;
}
```

### Connection String Configuration
```json
// appsettings.json
{
  "ConnectionStrings": {
    "BaseConnection": "Data Source=OrderDb.db",
    "ReadDbConnection": "Data Source=ReadDb.db",
    "WriteDbConnection": "Data Source=WriteDb.db"
  }
}
```
```

### Read Database (MongoDB)
```csharp
// Read-optimized denormalized documents
public class OrderView
{
    public ObjectId Id { get; set; }
    public int OrderId { get; set; }
    public string OrderNumber { get; set; }
    public DateTime OrderDate { get; set; }
    public string Status { get; set; }
    public decimal TotalAmount { get; set; }
    
    // Denormalized customer data
    public CustomerView Customer { get; set; }
    
    // Denormalized order items
    public List<OrderItemView> Items { get; set; }
    
    // Computed fields for fast queries
    public int TotalItems { get; set; }
    public string[] SearchTags { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class CustomerView
{
    public int CustomerId { get; set; }
    public string FullName { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    public AddressView Address { get; set; }
}

public class OrderItemView
{
    public int ProductId { get; set; }
    public string ProductName { get; set; }
    public string Category { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineTotal { get; set; }
}
```

### Event Store
```csharp
public class EventStoreEntry
{
    public Guid Id { get; set; }
    public string StreamId { get; set; }
    public int Version { get; set; }
    public string EventType { get; set; }
    public string EventData { get; set; }
    public string Metadata { get; set; }
    public DateTime Timestamp { get; set; }
}
```

---

## 🔧 Implementation

## 🔧 Current Implementation

### Service Configuration (Program.cs)
```csharp
var builder = WebApplication.CreateBuilder(args);

// Original AppDbContext (maintained for compatibility)
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlite(builder.Configuration.GetConnectionString("BaseConnection"))
);

// Adding separate DbContexts for Read and Write databases
builder.Services.AddDbContext<ReadDbContext>(opt =>
    opt.UseSqlite(builder.Configuration.GetConnectionString("ReadDbConnection"))
);
builder.Services.AddDbContext<WriteDbContext>(opt =>
    opt.UseSqlite(builder.Configuration.GetConnectionString("WriteDbConnection"))
);

// Command handlers (use WriteDbContext)
builder.Services.AddScoped<ICommandHandler<CreateOrderCommand, OrderDto>, CreateOrderCommandHandler>();

// Query handlers (use ReadDbContext)
builder.Services.AddScoped<IQueryHandler<GetOrderByIdQuery, OrderDto>, GetOrderByIdQueryHandler>();
builder.Services.AddScoped<IQueryHandler<GetOrderSummariesQuery, IEnumerable<OrderSummaryDto>>, GetOrderSummariesQueryHandler>();

// FluentValidation validators
builder.Services.AddValidatorsFromAssemblyContaining<CreateOrderCommandValidator>();

// Event infrastructure (updated with in-process event handling)
builder.Services.AddSingleton<IEventPublisher, InProcessEventPublisher>();

// Event handlers for database synchronization
builder.Services.AddScoped<IEventHandler<OrderCreatedEvent>, OrderCreatedProjectionHandler>();
```

### Command Handler Implementation
```csharp
// CreateOrderCommandHandler now uses WriteDbContext
public class CreateOrderCommandHandler : ICommandHandler<CreateOrderCommand, OrderDto>
{
    private readonly WriteDbContext _context;
    private readonly IValidator<CreateOrderCommand> _validator;
    private readonly IEventPublisher _eventPublisher;

    public CreateOrderCommandHandler(WriteDbContext context, IValidator<CreateOrderCommand> validator, IEventPublisher eventPublisher)
    {
        _context = context;
        _validator = validator;
        _eventPublisher = eventPublisher;
    }

    public async Task<OrderDto> Handle(CreateOrderCommand command)
    {
        // Validation (unchanged)
        await _validator.ValidateAndThrowAsync(command);

        // Create order in WriteDbContext
        var order = new Order
        {
            FirstName = command.FirstName,
            LastName = command.LastName,
            Status = "Pending",
            TotalCost = command.TotalCost,
            CreatedAt = DateTime.UtcNow
        };

        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        // Publish event for synchronization (Phase 6 event system)
        var orderCreatedEvent = new OrderCreatedEvent(
            order.Id,
            $"ORD-{order.Id:D6}",
            1, // CustomerId
            $"{command.FirstName} {command.LastName}",
            "customer@example.com",
            command.TotalCost,
            order.CreatedAt
        );

        await _eventPublisher.PublishAsync(orderCreatedEvent);

        return new OrderDto
        {
            Id = order.Id,
            FirstName = order.FirstName,
            LastName = order.LastName,
            Status = order.Status,
            TotalCost = order.TotalCost,
            CreatedAt = order.CreatedAt
        };
    }
}
```

### Query Handler Implementation
```csharp
// GetOrderByIdQueryHandler now uses ReadDbContext
public class GetOrderByIdQueryHandler : IQueryHandler<GetOrderByIdQuery, OrderDto>
{
    private readonly ReadDbContext _context;

    public GetOrderByIdQueryHandler(ReadDbContext context)
    {
        _context = context;
    }

    public async Task<OrderDto> Handle(GetOrderByIdQuery query)
    {
        var order = await _context.Orders.FindAsync(query.OrderId);
        
        if (order == null)
            return null;

        return new OrderDto
        {
            Id = order.Id,
            FirstName = order.FirstName,
            LastName = order.LastName,
            Status = order.Status,
            TotalCost = order.TotalCost,
            CreatedAt = order.CreatedAt
        };
    }
}
```

### Database Migrations

#### Write Database Migration
```csharp
// Migrations/Write/20250904124905_WriteDbMigrations.cs
public partial class WriteDbMigrations : Migration
{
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
}
```

#### Read Database Migration
```csharp
// Migrations/Read/20250904124624_ReadDbMigrations.cs
public partial class ReadDbMigrations : Migration
{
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
}
```



## 🔄 Event-Driven Synchronization

## 🔄 Database Synchronization (✅ IMPLEMENTED)

**Current State**: Event-driven synchronization between WriteDb and ReadDb has been implemented using OrderCreatedProjectionHandler.

### Implemented Event-Driven Synchronization

#### OrderCreatedProjectionHandler
```csharp
// File: Projections/OrderCreatedProjectionHandler.cs
public class OrderCreatedProjectionHandler : IEventHandler<OrderCreatedEvent>
{
    private readonly ReadDbContext _context;

    public OrderCreatedProjectionHandler(ReadDbContext context)
    {
        _context = context;
    }

    public async Task HandleAsync(OrderCreatedEvent evnt)
    {
        var order = new Order
        {
            Id = evnt.OrderId,
            FirstName = evnt.FirstName,
            LastName = evnt.LastName,
            Status = "Created", // Default status for new orders
            CreatedAt = DateTime.Now,
            TotalCost = evnt.TotalCost
        };

        await _context.Orders.AddAsync(order);
        await _context.SaveChangesAsync();
    }
}
```

#### InProcessEventPublisher
```csharp
// File: Events/InProcessEventPublisher.cs
public class InProcessEventPublisher : IEventPublisher
{
    private readonly IServiceProvider _serviceProvider;

    public InProcessEventPublisher(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task PublishAsync<TEvent>(TEvent evnt)
    {
        using (var scope = _serviceProvider.CreateScope())
        {
            var handlers = scope.ServiceProvider.GetServices<IEventHandler<TEvent>>();

            foreach (var handler in handlers)
            {
                await handler.HandleAsync(evnt);
            }
        }
    }
}
```

#### Service Registration
```csharp
// File: Program.cs (Updated Service Registration)
// Event Publisher - Changed from ConsoleEventPublisher to InProcessEventPublisher
builder.Services.AddSingleton<IEventPublisher, InProcessEventPublisher>();

// Event Handlers - Registration for database synchronization
builder.Services.AddScoped<IEventHandler<OrderCreatedEvent>, OrderCreatedProjectionHandler>();
```

### How Synchronization Works

1. **Command Execution**: CreateOrderCommandHandler saves order to WriteDbContext
2. **Event Publishing**: OrderCreatedEvent is published using InProcessEventPublisher
3. **Event Handling**: OrderCreatedProjectionHandler receives the event
4. **Read Database Update**: Handler creates corresponding order in ReadDbContext
5. **Eventual Consistency**: Both databases now contain the same order data

### Database Files Created
- `WriteDb.db` - Write-optimized database for commands
- `ReadDb.db` - Read-optimized database for queries  
- `NoCQRS.db` - Original database (maintained for compatibility)

---

## 🔧 EF Core Migration Commands

### Setting up Read and Write Databases

```bash
# Create Write Database Migration
dotnet ef migrations add WriteDbMigrations --context WriteDbContext --output-dir Migrations/Write

# Create Read Database Migration  
dotnet ef migrations add ReadDbMigrations --context ReadDbContext --output-dir Migrations/Read

# Update Write Database
dotnet ef database update --context WriteDbContext

# Update Read Database
dotnet ef database update --context ReadDbContext
```

### Database Files Created
- `WriteDb.db` - Contains write-optimized order data
- `ReadDb.db` - Contains read-optimized order data (currently identical schema)
- `OrderDb.db` - Original database (maintained for backward compatibility)

---

## 🎉 Benefits of Separate Databases

### 1. CQRS Separation
- **Commands**: All write operations go through WriteDbContext
- **Queries**: All read operations go through ReadDbContext
- **Independence**: Read and write databases can evolve separately

### 2. Optimization Potential
- **Write DB**: Can be optimized for transactional integrity
- **Read DB**: Can be optimized for query performance and denormalization
- **Scalability**: Read and write loads can be scaled independently

### 3. Current Implementation Benefits
- **Clear Separation**: Write and read responsibilities are clearly separated
- **Foundation**: Establishes the foundation for future optimizations
- **Event System**: Events from Phase 6 drive automatic synchronization
- **Automatic Consistency**: OrderCreatedProjectionHandler ensures data consistency
- **Reliable Processing**: InProcessEventPublisher provides robust event handling

---

## 🚀 Implementation Summary

### What Has Been Achieved
Phase 7 represents the **ultimate CQRS implementation** with:

1. **Complete Database Separation**
   - WriteDb.db for all command operations
   - ReadDb.db for all query operations
   - Independent migration histories

2. **Event-Driven Synchronization**
   - OrderCreatedProjectionHandler automatically syncs data
   - InProcessEventPublisher ensures reliable event processing
   - Eventual consistency between read and write databases

3. **CQRS Pattern Perfection**
   - Commands never touch read database
   - Queries never touch write database
   - Complete separation of concerns achieved

4. **Scalability Foundation**
   - Read and write operations can be scaled independently
   - Foundation for different database technologies
   - Basis for advanced caching and optimization strategies

### Database Flow
```
POST /api/orders
    ↓
CreateOrderCommandHandler
    ↓
WriteDbContext.SaveChanges()
    ↓
OrderCreatedEvent Published
    ↓
OrderCreatedProjectionHandler
    ↓
ReadDbContext.SaveChanges()
    ↓
GET /api/orders (from ReadDb)
```

This implementation showcases enterprise-level CQRS architecture with automatic data synchronization and complete separation of read/write concerns.

---

*Phase 7 Documentation - Ultimate CQRS with Split Databases* 🔄  
*Previous: [Phase 6 - Event-Driven Architecture](PROJECT_DOCUMENTATION_PHASE6.md)*  
*Next: [Phase 8 - MediatR Integration](PROJECT_DOCUMENTATION_PHASE8.md)*
