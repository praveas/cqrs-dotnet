# Update Order Implementation Guide

## 🎯 Overview
This document describes the implementation of the Update Order functionality using CQRS pattern with MediatR.

## 📋 Components Implemented

### 1. UpdateOrderCommand
**File**: `Commands/UpdateOrderCommand.cs`
```csharp
public record UpdateOrderCommand(
    int Id,
    string FirstName, 
    string LastName, 
    string Status, 
    decimal TotalCost
) : IRequest<OrderDto?>;
```

### 2. UpdateOrderCommandValidator
**File**: `Commands/UpdateOrderCommandValidator.cs`
- Validates ID > 0
- Validates FirstName and LastName (required, max 50 chars)
- Validates Status (must be: Pending, Processing, Shipped, Delivered, Cancelled)
- Validates TotalCost (> 0 and <= $100,000)

### 3. UpdateOrderCommandHandler
**File**: `Handlers/UpdateOrderCommandHandler.cs`
- Implements `IRequestHandler<UpdateOrderCommand, OrderDto?>`
- Uses WriteDbContext for data modification
- Publishes OrderUpdatedEvent for read database synchronization
- Returns null if order not found

### 4. UpdateOrderDto
**File**: `DTOs/UpdateOrderDto.cs`
- Clean API contract for client requests
- Extension method to convert to Command

### 5. OrderUpdatedEvent
**File**: `Events/OrderUpdatedEvent.cs`
- Implements `INotification`
- Contains both old and new status for auditing

### 6. OrderUpdatedProjectionHandler
**File**: `Projections/OrderUpdatedProjectionHandler.cs`
- Implements `INotificationHandler<OrderUpdatedEvent>`
- Synchronizes changes to ReadDbContext
- Handles edge cases where read DB might be out of sync

## 🔌 API Endpoint

### PUT /api/orders/{id}
**Request Body**:
```json
{
  "firstName": "John",
  "lastName": "Doe", 
  "status": "Processing",
  "totalCost": 99.99
}
```

**Responses**:
- **200 OK**: Order updated successfully
- **400 Bad Request**: Validation errors
- **404 Not Found**: Order not found

**Example Usage**:
```bash
curl -X PUT "http://localhost:5046/api/orders/1" \
  -H "Content-Type: application/json" \
  -d '{
    "firstName": "John",
    "lastName": "Smith",
    "status": "Processing", 
    "totalCost": 149.99
  }'
```

## 🔄 CQRS Flow

1. **Client Request**: PUT /api/orders/{id} with UpdateOrderDto
2. **DTO → Command**: Convert UpdateOrderDto to UpdateOrderCommand
3. **Validation**: FluentValidation rules applied
4. **Write Database**: Order updated in WriteDbContext
5. **Event Publishing**: OrderUpdatedEvent published via MediatR
6. **Read Database Sync**: OrderUpdatedProjectionHandler updates ReadDbContext
7. **Response**: Updated OrderDto returned to client

## ✅ Benefits

- **Separation of Concerns**: Write and read operations are separate
- **Event-Driven Sync**: Automatic synchronization between databases
- **Validation**: Comprehensive business rule validation
- **Testability**: Each component can be tested independently
- **Consistency**: Follows established CQRS patterns in the project

## 🚀 Testing

### Manual Testing
```bash
# Create an order first
curl -X POST "http://localhost:5046/api/orders" \
  -H "Content-Type: application/json" \
  -d '{
    "firstName": "Jane",
    "lastName": "Doe",
    "status": "Pending",
    "totalCost": 99.99
  }'

# Update the order
curl -X PUT "http://localhost:5046/api/orders/1" \
  -H "Content-Type: application/json" \
  -d '{
    "firstName": "Jane",
    "lastName": "Smith",
    "status": "Processing",
    "totalCost": 149.99
  }'

# Verify the update
curl -X GET "http://localhost:5046/api/orders/1"
```

## 🔧 Configuration

The UpdateOrderCommandValidator is automatically registered in Program.cs:
```csharp
builder.Services.AddScoped<IValidator<UpdateOrderCommand>, UpdateOrderCommandValidator>();
```

All handlers are automatically registered via MediatR:
```csharp
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Program).Assembly));
```

---

**Status**: ✅ **IMPLEMENTED** - Ready for use and testing
