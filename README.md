# OrderAPI - CQRS Implementation Project

## 🎯 Project Overview

This project demonstrates the evolution from a simple API to a fully-featured enterprise CQRS system through 8 distinct phases. Currently implementing **Phase 8: Enterprise MediatR Integration with Complete CRUD Operations**.

### Current Status: Phase 8 ✅ + Full CRUD ✅
- ✅ CQRS pattern with Commands and Queries
- ✅ Handler pattern implemented  
- ✅ OrderDto record for API responses
- ✅ Generic handler interfaces (ICommandHandler, IQueryHandler)
- ✅ Dependency injection configured
- ✅ Entity-to-DTO mapping in handlers
- ✅ FluentValidation with business rules
- ✅ Event-driven architecture with OrderCreatedEvent
- ✅ IEventPublisher with ConsoleEventPublisher
- ✅ OrderSummaryDto for efficient list operations
- ✅ Enhanced error handling with try-catch blocks
- ✅ **Separate Read/Write Databases with ReadDbContext and WriteDbContext**
- ✅ **Independent migrations for read and write databases**
- ✅ **MediatR Integration - Enterprise-grade CQRS with IRequestHandler and INotificationHandler**
- ✅ **Event-driven database synchronization using MediatR notifications**
- ✅ **Complete CRUD Operations - Create, Read, Update, Delete with full event synchronization**
- ✅ **Command handlers use WriteDbContext, Query handlers use ReadDbContext**
- ✅ **Event-driven database synchronization with OrderCreatedProjectionHandler**
- ✅ **InProcessEventPublisher for reliable event handling within the application**

---

## 🚀 Quick Start

### Prerequisites
- .NET 9.0 SDK
- VS Code or Visual Studio

### Run the Application
```bash
dotnet restore
dotnet run
```

### Test the API
```bash
# Create an order
curl -X POST http://localhost:5000/api/orders \
  -H "Content-Type: application/json" \
  -d '{
    "firstName": "John",
    "lastName": "Doe",
    "status": "Pending",
    "totalCost": 99.99
  }'

# Get all order summaries (new endpoint)
curl http://localhost:5000/api/orders

# Get order by ID
curl http://localhost:5000/api/orders/1
```

---

## 📚 Documentation

### 📖 Complete Documentation Suite
All project documentation is organized in the `docs/` folder:

**🎯 Start Here:**
- **[docs/README_DOCUMENTATION_INDEX.md](docs/README_DOCUMENTATION_INDEX.md)** - Complete documentation index and navigation

**🏗️ Architecture:**
- **[docs/ARCHITECTURE_DIAGRAMS.md](docs/ARCHITECTURE_DIAGRAMS.md)** - Visual architecture evolution for all 8 phases

**📑 Current Implementation:**
- **[docs/PROJECT_DOCUMENTATION.md](docs/PROJECT_DOCUMENTATION.md)** - Main documentation (updated with latest changes)
- **[docs/PROJECT_DOCUMENTATION_PHASE7.md](docs/PROJECT_DOCUMENTATION_PHASE7.md)** - Current separate databases implementation ✅

**🔮 Completed Phases:**
- **[docs/PROJECT_DOCUMENTATION_PHASE2.md](docs/PROJECT_DOCUMENTATION_PHASE2.md)** - CQRS implementation ✅
- **[docs/PROJECT_DOCUMENTATION_PHASE3.md](docs/PROJECT_DOCUMENTATION_PHASE3.md)** - DTOs implementation ✅  
- **[docs/PROJECT_DOCUMENTATION_PHASE4.md](docs/PROJECT_DOCUMENTATION_PHASE4.md)** - Validation with FluentValidation ✅
- **[docs/PROJECT_DOCUMENTATION_PHASE6.md](docs/PROJECT_DOCUMENTATION_PHASE6.md)** - Event-driven architecture ✅

**🔮 Future Phases:**
- **[docs/PROJECT_DOCUMENTATION_PHASE5.md](docs/PROJECT_DOCUMENTATION_PHASE5.md)** - Enhanced order management (Not Yet Implemented)
- **[docs/PROJECT_DOCUMENTATION_PHASE8.md](docs/PROJECT_DOCUMENTATION_PHASE8.md)** - MediatR enterprise solution

---

## 🏗️ Architecture Evolution

This project demonstrates 8 phases of architectural evolution:

| Phase | Status | Focus | Complexity |
|-------|--------|-------|------------|
| 1 | 📚 Reference | Basic CRUD | ⭐ |
| 2 | ✅ Complete | Simple CQRS | ⭐⭐ |
| 3 | ✅ Complete | DTOs | ⭐⭐ |
| 4 | ✅ Complete | Validation | ⭐⭐⭐ |
| 5 | 🔄 Not Implemented | Rich Domain | ⭐⭐⭐ |
| 6 | ✅ Complete | Events | ⭐⭐⭐⭐ |
| 7 | ✅ **Current** | Split DBs | ⭐⭐⭐⭐⭐ |
| 8 | 🔄 Ultimate | Enterprise | ⭐⭐⭐⭐⭐ |

---

## 🛠️ Current Implementation (Phase 8 + Complete CRUD)

### Project Structure
```
OrderAPI/
├── Commands/
│   ├── CreateOrderCommand.cs          # Create operations
│   ├── UpdateOrderCommand.cs          # Update operations  
│   ├── DeleteOrderCommand.cs          # Delete operations
│   └── *CommandValidator.cs           # FluentValidation rules
├── Queries/ 
│   ├── GetOrderByIdQuery.cs           # Single order retrieval
│   └── GetOrderSummariesQuery.cs      # All orders retrieval
├── Handlers/
│   ├── CreateOrderCommandHandler.cs    # Create business logic (WriteDbContext)
│   ├── UpdateOrderCommandHandler.cs    # Update business logic (WriteDbContext)
│   ├── DeleteOrderCommandHandler.cs    # Delete business logic (WriteDbContext)
│   ├── GetOrderByIdQueryHandler.cs     # Read business logic (ReadDbContext)
│   └── GetOrderSummariesQueryHandler.cs # List read logic (ReadDbContext)
├── Data/
│   ├── AppDbContext.cs                # Original Entity Framework context
│   ├── ReadDbContext.cs               # Read-optimized database context
│   └── WriteDbContext.cs              # Write-optimized database context
├── Migrations/
│   ├── Read/                          # Read database migrations
│   └── Write/                         # Write database migrations
├── Models/
│   └── Order.cs                       # Domain entity
├── DTOs/
│   ├── OrderDto.cs                    # API response contracts
│   ├── CreateOrderDto.cs              # Create request contracts
│   ├── UpdateOrderDto.cs              # Update request contracts
│   └── OrderSummaryDto.cs             # List view contracts
├── Projections/
│   ├── OrderCreatedProjectionHandler.cs   # Create event → read DB sync
│   ├── OrderUpdatedProjectionHandler.cs   # Update event → read DB sync
│   └── OrderDeletedProjectionHandler.cs   # Delete event → read DB sync
├── Events/
│   ├── OrderCreatedEvent.cs           # Create domain events
│   ├── OrderUpdatedEvent.cs           # Update domain events
│   ├── OrderDeletedEvent.cs           # Delete domain events
│   ├── IEventPublisher.cs             # Event publisher interface
│   ├── InProcessEventPublisher.cs     # In-process event handling
│   └── ConsoleEventPublisher.cs       # Console event logging
├── docs/                              # All documentation
├── Program.cs                         # Complete CRUD API endpoints with MediatR
└── ...
```

### Key Features
- **Complete CRUD Operations**: Full Create, Read, Update, Delete functionality
- **CQRS Pattern**: Separate commands (write) and queries (read)
- **MediatR Integration**: Enterprise-grade CQRS with IRequestHandler and INotificationHandler
- **Separate Databases**: WriteDbContext for commands, ReadDbContext for queries
- **Handler Pattern**: Business logic encapsulated in handlers
- **Independent Migrations**: Separate migration histories for read and write databases
- **DTOs**: Stable API contracts with OrderDto, CreateOrderDto, UpdateOrderDto
- **Validation**: FluentValidation with business rules for all operations
- **Event-Driven Synchronization**: Automatic database sync via MediatR notifications
- **Database Files**: WriteDb.db, ReadDb.db, and original OrderDb.db

---

## 🎓 Educational Value

### For Junior Developers
This project serves as a comprehensive learning resource showing:
1. **Progressive Complexity**: From simple CRUD to enterprise patterns
2. **Real Implementation**: Working code, not just theory
3. **Best Practices**: Modern .NET development patterns
4. **Architecture Evolution**: How systems grow and scale

### Concepts Demonstrated
- **CQRS**: Command Query Responsibility Segregation with separate databases
- **Database Separation**: Read and write database optimization
- **Clean Architecture**: Separation of concerns with handlers
- **Domain-Driven Design**: Business logic organization
- **Event-Driven Architecture**: Domain events for cross-cutting concerns
- **Modern .NET**: Latest C# features and patterns

---

## 🚀 Next Steps

### Immediate (Phase 9)
1. ✅ MediatR implementation completed - Enterprise-level message handling
2. Add comprehensive logging and monitoring
3. Implement advanced caching strategies
4. Add API documentation with Swagger/OpenAPI
5. Implement health checks and metrics

### Future Enhancements
1. Implement event-driven synchronization between read/write databases
2. Add real-time notifications with SignalR
3. Implement comprehensive testing strategies
2. Add mapping between DTOs and commands/queries
3. Support multiple API versions

### Future Phases
1. ✅ **Phase 4**: Add comprehensive validation with FluentValidation
2. **Phase 5**: Implement full CRUD with complex domain models *(Not Yet Implemented)*
3. ✅ **Phase 6**: Introduce event-driven architecture
4. ✅ **Phase 7**: Separate read/write databases
5. ✅ **Phase 8**: Full enterprise solution with MediatR

---

## 📞 Getting Started with Documentation

1. **New to the Project?** Start with [docs/README_DOCUMENTATION_INDEX.md](docs/README_DOCUMENTATION_INDEX.md)
2. **Want to Understand Current Code?** Read [docs/PROJECT_DOCUMENTATION_PHASE2.md](docs/PROJECT_DOCUMENTATION_PHASE2.md)
3. **Planning Next Steps?** Check [docs/PROJECT_DOCUMENTATION_PHASE3.md](docs/PROJECT_DOCUMENTATION_PHASE3.md)
4. **Visual Learner?** Review [docs/ARCHITECTURE_DIAGRAMS.md](docs/ARCHITECTURE_DIAGRAMS.md)

---

## 🤝 Contributing

This project follows incremental architecture evolution. When contributing:

1. **Follow Current Phase Patterns**: Maintain consistency with Phase 2 implementation
2. **Update Documentation**: Keep docs synchronized with code changes
3. **Plan for Future**: Consider how changes support upcoming phases
4. **Test Changes**: Ensure new code doesn't break existing functionality

---

**Current Version**: v0.8.0 (Phase 8 - MediatR Enterprise) ✅  
**Next Target**: v0.9.0 (Phase 9 - Observability & Monitoring) 🔄  
**Ultimate Goal**: v1.0.0 (Phase 10 - Production Ready) 🎯
