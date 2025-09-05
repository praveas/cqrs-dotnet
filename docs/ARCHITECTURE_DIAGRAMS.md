# OrderAPI - Architecture Evolution Diagrams

This document shows the evolution of our OrderAPI architecture through different phases of implementation.

---

## Phase 1: Basic Minimal API with CRUD (No CQRS)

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

**Characteristics:**
- Direct database access from API endpoints
- No separation of concerns
- Simple CRUD operations
- Entity Framework Core for data access
- Single layer architecture

---

## Phase 2: Simple CQRS Implementation ✅ COMPLETED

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

**Characteristics:**
- Command and Query separation
- Handler pattern implemented
- Static handler methods
- Still using entity models directly
- Foundation for CQRS established

---

## Phase 3: CQRS with DTOs ✅ COMPLETED

```
┌─────────────────┐    ┌──────────────────┐    ┌─────────────────┐    ┌─────────────────┐    ┌─────────────────┐
│   HTTP Client   │    │   Minimal API    │    │      DTOs       │    │    Handlers     │    │   SQLite DB     │
│                 │    │                  │    │                 │    │                 │    │                 │
│ CreateOrderDto  │───▶│  MapPost()       │───▶│ CreateOrderDto  │───▶│ CreateOrderCmd  │───▶│   Orders Table  │
│                 │    │                  │    │       ↓         │    │    Handler      │    │                 │
│                 │    │                  │    │ CreateOrderCmd  │    │                 │    │                 │
│                 │    │                  │    │                 │    │                 │    │                 │
│ GET /orders/id  │───▶│  MapGet()        │───▶│ OrderDto        │◄───│ GetOrderByIdQ   │───▶│                 │
│                 │    │                  │    │                 │    │    Handler      │    │                 │
│                 │    │                  │    │                 │    │                 │    │                 │
└─────────────────┘    └──────────────────┘    └─────────────────┘    └─────────────────┘    └─────────────────┘

DTO Layer:  Input DTOs ──▶ Commands/Queries ──▶ Handlers ──▶ Output DTOs
```

**Characteristics:**
- Input/Output DTOs for API contracts
- Separation of API models from domain models
- Mapping between DTOs and Commands/Queries
- Better API versioning support

---

## Phase 4: CQRS with Validation ✅ COMPLETED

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
│                 │    │                  │    │                 │    │                 │    │                 │    │                 │
└─────────────────┘    └──────────────────┘    └─────────────────┘    └─────────────────┘    └─────────────────┘    └─────────────────┘

Validation Layer: FluentValidation ──▶ Commands/Queries ──▶ Handlers
```

**Characteristics:**
- FluentValidation integration
- Input validation before processing
- Proper error responses
- Business rule validation

---

## Phase 5: Enhanced Order Management (Future Phase)

```
┌─────────────────┐    ┌──────────────────┐    ┌─────────────────┐    ┌─────────────────┐    ┌─────────────────┐
│   HTTP Client   │    │   Minimal API    │    │   Validators    │    │    Handlers     │    │   SQLite DB     │
│                 │    │                  │    │                 │    │                 │    │                 │
│ CreateOrder     │───▶│  POST /orders    │───▶│ Validation      │───▶│ CreateOrder     │───▶│   Orders        │
│ UpdateOrder     │───▶│  PUT /orders/id  │───▶│                 │───▶│ UpdateOrder     │───▶│   OrderItems    │
│ DeleteOrder     │───▶│  DELETE /orders  │───▶│                 │───▶│ DeleteOrder     │───▶│   Customers     │
│ GetOrders       │───▶│  GET /orders     │───▶│                 │───▶│ GetOrders       │───▶│                 │
│ GetOrderById    │───▶│  GET /orders/id  │───▶│                 │───▶│ GetOrderById    │───▶│                 │
│                 │    │                  │    │                 │    │                 │    │                 │
└─────────────────┘    └──────────────────┘    └─────────────────┘    └─────────────────┘    └─────────────────┘

Domain Models: Order ──▶ OrderItem ──▶ Customer
Business Logic: Order Status Management, Calculations, Business Rules
```

**Characteristics:**
- Full CRUD operations
- Complex domain models
- Business logic in handlers
- Multiple related entities

---

## Phase 6: Event-Driven Architecture ✅ CURRENT PHASE

```
┌─────────────────┐    ┌──────────────────┐    ┌─────────────────┐    ┌─────────────────┐    ┌─────────────────┐
│   HTTP Client   │    │   Minimal API    │    │    Handlers     │    │     Events      │    │   SQLite DB     │
│                 │    │                  │    │                 │    │                 │    │                 │
│ CreateOrder     │───▶│  POST /orders    │───▶│ CreateOrder     │───▶│ OrderCreated    │───▶│   Orders        │
│                 │    │                  │    │    Handler      │    │     Event       │    │                 │
│                 │    │                  │    │                 │    │        │        │    │                 │
│                 │    │                  │    │                 │    │        ▼        │    │                 │
│                 │    │                  │    │                 │    ┌─────────────────┐    │                 │
│                 │    │                  │    │                 │    │ Event Handlers  │    │                 │
│                 │    │                  │    │                 │    │                 │    │                 │
│                 │    │                  │    │                 │    │ • Send Email    │    │                 │
│                 │    │                  │    │                 │    │ • Update Stock  │    │                 │
│                 │    │                  │    │                 │    │ • Log Activity  │    │                 │
│                 │    │                  │    │                 │    └─────────────────┘    │                 │
└─────────────────┘    └──────────────────┘    └─────────────────┘    └─────────────────┘    └─────────────────┘

Event Flow: Command ──▶ Handler ──▶ Domain Event ──▶ Event Handlers
```

**Characteristics:**
- Domain events
- Event-driven side effects
- Decoupled business processes
- Eventual consistency

---

## Phase 7: CQRS with Separate Read/Write Databases ✅ IMPLEMENTED

```
┌─────────────────┐    ┌──────────────────┐    ┌─────────────────┐    ┌─────────────────┐
│   HTTP Client   │    │   Minimal API    │    │ Command Side    │    │   Write DB      │
│                 │    │                  │    │                 │    │  (PostgreSQL)   │
│ Commands        │───▶│  POST, PUT, DEL  │───▶│ Command         │───▶│                 │
│ (Write Ops)     │    │                  │    │ Handlers        │    │   Orders        │
│                 │    │                  │    │                 │    │   OrderItems    │
│                 │    │                  │    │                 │    │   Audit Log     │
│                 │    │                  │    │        │        │    │                 │
│                 │    │                  │    │        ▼        │    └─────────────────┘
│                 │    │                  │    ┌─────────────────┐    
│                 │    │                  │    │ Event Publisher │    ┌─────────────────┐
│                 │    │                  │    │                 │───▶│   Read DB       │
│                 │    │                  │    └─────────────────┘    │   (MongoDB)     │
│                 │    │                  │    ┌─────────────────┐    │                 │
│ Queries         │───▶│  GET            │───▶│ Query           │───▶│ Denormalized    │
│ (Read Ops)      │    │                  │    │ Handlers        │    │ Order Views     │
│                 │    │                  │    │                 │    │ Fast Lookups    │
└─────────────────┘    └──────────────────┘    └─────────────────┘    └─────────────────┘

Separation: Commands ──▶ Write DB ──▶ Events ──▶ Read DB ◄── Queries
```

**Characteristics:**
- Separate databases for reads and writes
- Optimized for different access patterns
- Event-driven synchronization implemented
- Ultimate CQRS implementation with automatic data consistency

---

## Phase 8: MediatR Integration (Future Phase)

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
│                 │    │                  │    │ └─────────────┘ │    │                 │    │                 │
└─────────────────┘    └──────────────────┘    └─────────────────┘    └─────────────────┘    └─────────────────┘

MediatR Pipeline: Request ──▶ Behaviors ──▶ Handler ──▶ Response
```

**Characteristics:**
- MediatR for request/response pattern
- Pipeline behaviors for cross-cutting concerns
- Dependency injection throughout
- Clean architecture principles
- Enterprise-ready solution

---

## Summary of Evolution

| Phase | Architecture | Complexity | Benefits |
|-------|-------------|------------|----------|
| 1 | Minimal API + EF | Low | Simple, Fast development |
| 2 | Simple CQRS | Medium | Separation of concerns |
| 3 | CQRS + DTOs | Medium | API contract stability |
| 4 | + Validation | Medium-High | Data integrity |
| 5 | + Full CRUD | High | Complete functionality |
| 6 | + Events | High | Loose coupling |
| 7 | + Split DBs | Very High | Ultimate scalability |
| 8 | + MediatR | Very High | Enterprise patterns |

Each phase builds upon the previous one, gradually introducing more sophisticated patterns and capabilities while maintaining the core CQRS principles.
