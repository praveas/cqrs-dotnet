# OrderAPI - Phase 5 Documentation
## Enhanced Order Management (Future Phase)

**Version**: v0.5.0-phase5  
**Date**: September 4, 2025  
**Status**: 🔄 Not Yet Implemented  

---

## 🎯 Phase 5 Overview

Phase 5 transforms the simple order system into a comprehensive order management platform with full CRUD operations, complex domain models, and advanced business logic.

**Current Status**: The basic CQRS architecture is complete through Phase 7, but the rich domain models and full CRUD operations planned for Phase 5 have not yet been implemented. The current Order model remains simple with basic properties only.

### Key Features Still To Implement
- 🔄 **Full CRUD Operations**: Create, Read, Update, Delete for orders
- 🔄 **Complex Domain Models**: Orders, OrderItems, Customers, Products  
- 🔄 **Advanced Queries**: Search, filtering, pagination, sorting
- 🔄 **Business Logic**: Order calculations, status workflows, inventory management
- 🔄 **Relationships**: Proper entity relationships and navigation properties

### What Currently Exists
- ✅ **Basic Order Model**: Simple Order entity with FirstName, LastName, Status, TotalCost
- ✅ **CQRS Foundation**: Commands, Queries, Handlers established
- ✅ **Separate Databases**: Read/Write database separation implemented
- ✅ **Event System**: Event-driven synchronization in place

---

## 🏗️ Enhanced Domain Model

```
┌─────────────────┐    ┌─────────────────┐    ┌─────────────────┐
│    Customer     │    │      Order      │    │   OrderItem     │
├─────────────────┤    ├─────────────────┤    ├─────────────────┤
│ Id              │◄──┤ CustomerId      │    │ Id              │
│ FirstName       │    │ OrderNumber     │◄──┤ OrderId         │
│ LastName        │    │ OrderDate       │    │ ProductId       │
│ Email           │    │ Status          │    │ Quantity        │
│ Phone           │    │ TotalAmount     │    │ UnitPrice       │
│ Address         │    │ ShippingAddress │    │ LineTotal       │
│ CreatedAt       │    │ CreatedAt       │    │ CreatedAt       │
└─────────────────┘    │ UpdatedAt       │    └─────────────────┘
                       └─────────────────┘              │
                                                        │
                       ┌─────────────────┐              │
                       │    Product      │◄─────────────┘
                       ├─────────────────┤
                       │ Id              │
                       │ Name            │
                       │ Price           │
                       │ StockQuantity   │
                       │ Category        │
                       │ IsActive        │
                       └─────────────────┘
```

---

## � Current vs Planned Implementation

### Current Implementation (Simple Order Model)
```csharp
// File: Models/Order.cs (Currently Implemented)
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

**Limitations of Current Model:**
- No separate Customer entity
- No OrderItems or Product relationships
- Limited to basic CRUD operations
- No complex business logic
- No order calculations or workflows

### Planned Enhanced Implementation

The enhanced domain model below shows what Phase 5 aims to implement:

## �💻 Enhanced Implementation

### Domain Models

**Customer.cs**
```csharp
public class Customer
{
    public int Id { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string Email { get; set; }
    public string? Phone { get; set; }
    public required string Address { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    
    // Navigation properties
    public List<Order> Orders { get; set; } = new();
    
    // Computed properties
    public string FullName => $"{FirstName} {LastName}";
}
```

**Order.cs (Enhanced)**
```csharp
public class Order
{
    public int Id { get; set; }
    public required string OrderNumber { get; set; }
    public DateTime OrderDate { get; set; }
    public required string Status { get; set; }
    public decimal TotalAmount { get; set; }
    public string? ShippingAddress { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    
    // Foreign keys
    public int CustomerId { get; set; }
    
    // Navigation properties
    public Customer Customer { get; set; } = null!;
    public List<OrderItem> OrderItems { get; set; } = new();
    
    // Business methods
    public void CalculateTotal()
    {
        TotalAmount = OrderItems.Sum(item => item.LineTotal);
    }
    
    public bool CanBeCancelled()
    {
        return Status == "Pending" || Status == "Processing";
    }
}
```

**OrderItem.cs**
```csharp
public class OrderItem
{
    public int Id { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineTotal { get; set; }
    public DateTime CreatedAt { get; set; }
    
    // Foreign keys
    public int OrderId { get; set; }
    public int ProductId { get; set; }
    
    // Navigation properties
    public Order Order { get; set; } = null!;
    public Product Product { get; set; } = null!;
    
    // Business methods
    public void CalculateLineTotal()
    {
        LineTotal = Quantity * UnitPrice;
    }
}
```

---

## 🔌 Complete API Endpoints

### Order Management
```csharp
// Create Order
app.MapPost("api/orders", CreateOrder);

// Get all orders with filtering/pagination
app.MapGet("api/orders", GetOrders);

// Get order by ID
app.MapGet("api/orders/{id}", GetOrderById);

// Update order
app.MapPut("api/orders/{id}", UpdateOrder);

// Delete order
app.MapDelete("api/orders/{id}", DeleteOrder);

// Update order status
app.MapPatch("api/orders/{id}/status", UpdateOrderStatus);

// Add item to order
app.MapPost("api/orders/{id}/items", AddOrderItem);

// Remove item from order
app.MapDelete("api/orders/{id}/items/{itemId}", RemoveOrderItem);
```

### Customer Management
```csharp
// Customer CRUD operations
app.MapPost("api/customers", CreateCustomer);
app.MapGet("api/customers", GetCustomers);
app.MapGet("api/customers/{id}", GetCustomerById);
app.MapPut("api/customers/{id}", UpdateCustomer);
app.MapDelete("api/customers/{id}", DeleteCustomer);

// Customer orders
app.MapGet("api/customers/{id}/orders", GetCustomerOrders);
```

---

## 🔍 Advanced Queries

### Get Orders with Filtering
```csharp
public record GetOrdersQuery(
    string? Status = null,
    DateTime? FromDate = null,
    DateTime? ToDate = null,
    int? CustomerId = null,
    int PageNumber = 1,
    int PageSize = 10,
    string SortBy = "OrderDate",
    string SortDirection = "DESC"
);

public class GetOrdersQueryHandler
{
    public static async Task<PagedResult<Order>> Handle(GetOrdersQuery query, AppDbContext context)
    {
        var ordersQuery = context.Orders
            .Include(o => o.Customer)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
            .AsQueryable();
        
        // Apply filters
        if (!string.IsNullOrEmpty(query.Status))
            ordersQuery = ordersQuery.Where(o => o.Status == query.Status);
            
        if (query.FromDate.HasValue)
            ordersQuery = ordersQuery.Where(o => o.OrderDate >= query.FromDate);
            
        if (query.ToDate.HasValue)
            ordersQuery = ordersQuery.Where(o => o.OrderDate <= query.ToDate);
            
        if (query.CustomerId.HasValue)
            ordersQuery = ordersQuery.Where(o => o.CustomerId == query.CustomerId);
        
        // Apply sorting
        ordersQuery = query.SortBy.ToLower() switch
        {
            "orderdate" => query.SortDirection.ToUpper() == "ASC" 
                ? ordersQuery.OrderBy(o => o.OrderDate)
                : ordersQuery.OrderByDescending(o => o.OrderDate),
            "totalamount" => query.SortDirection.ToUpper() == "ASC"
                ? ordersQuery.OrderBy(o => o.TotalAmount)
                : ordersQuery.OrderByDescending(o => o.TotalAmount),
            _ => ordersQuery.OrderByDescending(o => o.OrderDate)
        };
        
        // Apply pagination
        var totalCount = await ordersQuery.CountAsync();
        var orders = await ordersQuery
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync();
        
        return new PagedResult<Order>
        {
            Items = orders,
            TotalCount = totalCount,
            PageNumber = query.PageNumber,
            PageSize = query.PageSize,
            TotalPages = (int)Math.Ceiling((double)totalCount / query.PageSize)
        };
    }
}
```

---

## 🎉 Business Logic Examples

### Order Status Workflow
```csharp
public class UpdateOrderStatusCommandHandler
{
    public static async Task<Order?> Handle(UpdateOrderStatusCommand command, AppDbContext context)
    {
        var order = await context.Orders.FindAsync(command.OrderId);
        if (order == null) return null;
        
        // Business rule validation
        if (!IsValidStatusTransition(order.Status, command.NewStatus))
        {
            throw new InvalidOperationException($"Cannot change status from {order.Status} to {command.NewStatus}");
        }
        
        // Apply status change
        order.Status = command.NewStatus;
        order.UpdatedAt = DateTime.UtcNow;
        
        // Business logic based on new status
        switch (command.NewStatus)
        {
            case "Processing":
                await ReserveInventory(order, context);
                break;
            case "Completed":
                await FinalizeInventory(order, context);
                await SendOrderCompletionEmail(order);
                break;
            case "Cancelled":
                await ReleaseInventory(order, context);
                await SendCancellationEmail(order);
                break;
        }
        
        await context.SaveChangesAsync();
        return order;
    }
    
    private static bool IsValidStatusTransition(string currentStatus, string newStatus)
    {
        return currentStatus switch
        {
            "Pending" => newStatus is "Processing" or "Cancelled",
            "Processing" => newStatus is "Completed" or "Cancelled",
            "Completed" => false, // No transitions allowed
            "Cancelled" => false, // No transitions allowed
            _ => false
        };
    }
}
```

---

*Phase 5 Documentation - Enhanced Order Management* 🔄  
*Previous: [Phase 4 - CQRS with Validation](PROJECT_DOCUMENTATION_PHASE4.md)*  
*Next: [Phase 6 - Event-Driven Architecture](PROJECT_DOCUMENTATION_PHASE6.md)*
