using Application.Common.CQS.Queries;
using Application.Common.Extensions;
using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.InventoryTransactionManager.Queries;


public record GetInventoryStockListDto
{
    public string? StatusName { get; init; }
    public string? WarehouseId { get; set; }
    public string? WarehouseName { get; init; }
    public string? ProductId { get; set; }
    public string? ProductName { get; init; }
    public string? ProductNumber { get; init; }
    public double? Stock { get; init; }
    public double? SafetyStock { get; init; }
    public double? ReservedStock { get; init; }
    public double? AvailableStock { get; init; }
    public DateTime? CreatedAtUtc { get; init; }
}


public class GetInventoryStockListProfile : Profile
{
    public GetInventoryStockListProfile()
    {
    }
}

public class GetInventoryStockListResult
{
    public List<GetInventoryStockListDto>? Data { get; init; }
}

public class GetInventoryStockListRequest : IRequest<GetInventoryStockListResult>
{
    public bool IsDeleted { get; init; } = false;
}


public class GetInventoryStockListHandler : IRequestHandler<GetInventoryStockListRequest, GetInventoryStockListResult>
{
    private readonly IMapper _mapper;
    private readonly IQueryContext _context;

    public GetInventoryStockListHandler(IMapper mapper, IQueryContext context)
    {
        _mapper = mapper;
        _context = context;
    }

    public async Task<GetInventoryStockListResult> Handle(GetInventoryStockListRequest request, CancellationToken cancellationToken)
    {
        var query = _context
            .InventoryTransaction
            .AsNoTracking()
            .ApplyIsDeletedFilter(request.IsDeleted)
            .Include(x => x.Warehouse)
            .Include(x => x.Product)
            .Where(x =>
                x.Product!.Physical == true &&
                x.Warehouse!.SystemWarehouse == false &&
                x.Status == Domain.Enums.InventoryTransactionStatus.Confirmed
            )
            .GroupBy(x => new { x.WarehouseId, x.ProductId })
            .Select(group => new GetInventoryStockListDto
            {
                WarehouseId = group.Key.WarehouseId,
                ProductId = group.Key.ProductId,
                WarehouseName = group.Max(x => x.Warehouse!.Name),
                ProductName = group.Max(x => x.Product!.Name),
                ProductNumber = group.Max(x => x.Product!.Number),
                Stock = group.Sum(x => x.Stock),
                StatusName = group.Max(x => x.Status.ToString()),
                CreatedAtUtc = group.Max(x => x.CreatedAtUtc)
            })
            .AsQueryable();

        var entities = await query.ToListAsync(cancellationToken);

        // Fetch safety stock and reservations
        var productIds = entities.Select(x => x.ProductId).Where(id => id != null).Distinct().ToList();
        
        var safetyStocks = await _context.Product
            .AsNoTracking()
            .Where(x => productIds.Contains(x.Id))
            .ToDictionaryAsync(x => x.Id!, x => x.SafetyStock ?? 0, cancellationToken);

        var reservedStocks = await _context.SalesOrderItem
            .AsNoTracking()
            .Include(x => x.SalesOrder)
            .Where(x => productIds.Contains(x.ProductId) && x.SalesOrder!.OrderStatus == Domain.Enums.SalesOrderStatus.Draft)
            .GroupBy(x => x.ProductId)
            .Select(g => new { ProductId = g.Key, Reserved = g.Sum(x => x.Quantity ?? 0) })
            .ToDictionaryAsync(x => x.ProductId!, x => x.Reserved, cancellationToken);

        var enrichedEntities = entities.Select(x => {
            var safety = safetyStocks.GetValueOrDefault(x.ProductId!);
            var reserved = reservedStocks.GetValueOrDefault(x.ProductId!);
            var physical = x.Stock ?? 0;
            return x with {
                SafetyStock = safety,
                ReservedStock = reserved,
                AvailableStock = physical - safety - reserved
            };
        }).ToList();

        return new GetInventoryStockListResult
        {
            Data = enrichedEntities
        };
    }


}



