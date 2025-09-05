
using MediatR;
using Microsoft.EntityFrameworkCore;
using SQLitePCL;

public class GetOrderSummariesQueryHandler : IRequestHandler<GetOrderSummariesQuery, List<OrderSummaryDto>>
{
    private readonly ReadDbContext _context;
    public GetOrderSummariesQueryHandler(ReadDbContext context)
    {
        _context = context;
    }
    public async Task<List<OrderSummaryDto>> Handle(GetOrderSummariesQuery request, CancellationToken cancellationToken)
    {
        return await _context.Orders
            .AsNoTracking() // Ensures the entities are not tracked by the context
            .Select(o => new OrderSummaryDto(
                o.Id,
                $"{o.FirstName} {o.LastName}",
                o.Status,
                o.TotalCost
            )).ToListAsync(cancellationToken);
    }
}