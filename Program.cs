// Here, we are telling our program what to do when someone wants to add a new order.
// It's like saying, "If someone sends us a new order, let's save it in our list and 
// tell them where to find it!"
using System.Windows.Input;
using Microsoft.AspNetCore.Mvc.RazorPages.Infrastructure;
using Microsoft.EntityFrameworkCore;
using FluentValidation;
using MediatR;

var builder = WebApplication.CreateBuilder(args);

// builder.Services.AddDbContext<AppDbContext>(opt =>
//     opt.UseSqlite(builder.Configuration.GetConnectionString("BaseConnection"))
// );

// Adding separate DbContexts for Read and Write databases
builder.Services.AddDbContext<ReadDbContext>(opt =>
    opt.UseSqlite(builder.Configuration.GetConnectionString("ReadDbConnection"))
);
builder.Services.AddDbContext<WriteDbContext>(opt =>
    opt.UseSqlite(builder.Configuration.GetConnectionString("WriteDbConnection"))
);

// dependency injection for handlers can be added here if needed
// builder.Services.AddScoped<ICommandHandler<CreateOrderCommand, OrderDto>, CreateOrderCommandHandler>();
// builder.Services.AddScoped<IQueryHandler<GetOrderByIdQuery, OrderDto>, GetOrderByIdQueryHandler>();

// Register FluentValidation validators
builder.Services.AddScoped<IValidator<CreateOrderCommand>, CreateOrderCommandValidator>();
builder.Services.AddScoped<IValidator<UpdateOrderCommand>, UpdateOrderCommandValidator>();
builder.Services.AddScoped<IValidator<DeleteOrderCommand>, DeleteOrderCommandValidator>();

// Registering QueryHandler for GetOrderSummariesQuery
// builder.Services.AddScoped<IQueryHandler<GetOrderSummariesQuery, List<OrderSummaryDto>>, GetOrderSummariesQueryHandler>();

// Registering EventPublisher for publishing events
// In a real-world application, this could be an implementation that publishes to a message broker
// like RabbitMQ, Kafka, etc. Here, we are using a simple console logger for demonstration.
// swaping ConsoleEventPublisher to InProcessEventPublisher
// builder.Services.AddSingleton<IEventPublisher, InProcessEventPublisher>();

// Registering Event Handlers
// builder.Services.AddScoped<IEventHandler<OrderCreatedEvent>, OrderCreatedProjectionHandler>();

// add mediatr
// adds MediatR to the service collection and registers all handlers from the current assembly
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Program).Assembly));

var app = builder.Build();

// This line ensures that our database is created when the application starts.
// app.MapPost("api/orders", async (AppDbContext context, Order order) =>
// app.MapPost("api/orders", async (AppDbContext context, CreateOrderCommand command) =>
// app.MapPost("api/orders", async (ICommandHandler<CreateOrderCommand, OrderDto> handler, CreateOrderCommand command) =>
app.MapPost("api/orders", async (IMediator mediator, CreateOrderCommand command) =>
{
    // await context.Orders.AddAsync(order);
    // await context.SaveChangesAsync();

    // var createdOrder = await CreateOrderCommandHandler.Handle(command, context);

    try
    {
        // var createdOrder = await handler.HandleAsync(command);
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

    // using string interpolation to create the URL of the newly created order
    // return Results.Created($"/api/orders/{order.Id}", order);
    
});

// app.MapGet("api/orders/{id}", async (AppDbContext context, int id) =>
// app.MapGet("api/orders/{id}", async (IQueryHandler<GetOrderByIdQuery, OrderDto> handler, int id) =>
app.MapGet("api/orders/{id}", async (IMediator mediator, int id) =>
{
    // var order = await context.Orders.FirstOrDefaultAsync(o => o.Id == id);
    // var order = await GetOrderByIdQueryHandler.Handle(new GetOrderByIdQuery(id), context);
    // var order = await handler.HandleAsync(new GetOrderByIdQuery(id));
    var order = await mediator.Send(new GetOrderByIdQuery(id));
    if (order == null)
    {
        return Results.NotFound();
    }

    return Results.Ok(order);
});

// app.MapGet("api/orders", async (IQueryHandler<GetOrderSummariesQuery, List<OrderSummaryDto>> handler) =>
app.MapGet("api/orders", async (IMediator mediator) =>
{
    // var summaries = await handler.HandleAsync(new GetOrderSummariesQuery());
    var summaries = await mediator.Send(new GetOrderSummariesQuery());
    return Results.Ok(summaries);
});

// PUT endpoint - Update existing order
app.MapPut("api/orders/{id}", async (IMediator mediator, int id, UpdateOrderDto dto) =>
{
    try
    {
        var command = dto.ToCommand(id);
        var updatedOrder = await mediator.Send(command);
        if (updatedOrder == null)
        {
            return Results.NotFound($"Order with ID {id} not found");
        }
        return Results.Ok(updatedOrder);
    }
    catch (ValidationException ex)
    {
        var errors = ex.Errors.Select(e => new { e.PropertyName, e.ErrorMessage });
        return Results.BadRequest(errors);
    }
});

// DELETE endpoint - Delete existing order
app.MapDelete("api/orders/{id}", async (IMediator mediator, int id) =>
{
    try
    {
        var command = new DeleteOrderCommand(id);
        var result = await mediator.Send(command);
        if (!result)
        {
            return Results.NotFound($"Order with ID {id} not found");
        }
        return Results.NoContent(); // 204 No Content - successfully deleted
    }
    catch (ValidationException ex)
    {
        var errors = ex.Errors.Select(e => new { e.PropertyName, e.ErrorMessage });
        return Results.BadRequest(errors);
    }
});

app.Run();

