using Dapper;
using MediatR;
using Microsoft.Data.SqlClient;
using RapidEFCoreProject.Features.CommandQuery.Queries;
using RapidEFCoreProject.Features.DataAccess;
using RapidEFCoreProject.Features.ModelDto.GetAllDto;

namespace RapidEFCoreProject.Features.CommandQuery.Handlers
{
    public class GetAllPurchaseOrdersQueryHandler: DapperBaseConnection, IRequestHandler<GetAllPurchaseOrdersQuery, List<PurchaseOrderDto>>
    {
        public GetAllPurchaseOrdersQueryHandler(IConfiguration configuration) : base(configuration) { }

        public async Task<List<PurchaseOrderDto>> Handle(GetAllPurchaseOrdersQuery request, CancellationToken cancellationToken)
        {
            using var connection = (SqlConnection)CreateConnection();
            await connection.OpenAsync(cancellationToken);

            var orderSql = @"
            SELECT
                Id,
                DocumentNumber,
                DocumentDate,
                OrderNumber,
                OrderDate,
                Subtotal,
                Discount,
                NetTotal
            FROM PurchaseOrders
            ORDER BY DocumentDate DESC;";

            var detailSql = @"
            SELECT
                Id,
                OrderId,
                ItemId,
                UnitId,
                Qty,
                Cost,
                Amount
            FROM PurchaseOrderDetails;";

            var historySql = @"
            SELECT
                Id,
                OrderId,
                OrderType,
                SupplierId,
                ItemId,
                UnitId,
                DocumentNumber,
                DocumentDate,
                OrderNumber,
                OrderDate,
                Notes,
                Subtotal,
                Discount,
                NetTotal,
                Qty,
                Cost,
                Amount,
                Browser,
                Location,
                DeviceIP,
                MapURL,
                DeviceName,
                Latitude,
                Longitude,
                ActionTypeId,
                ActionBy,
                ActionAt
            FROM PurchaseOrderHistories
            ORDER BY ActionAt;";

            var orders = (await connection.QueryAsync<PurchaseOrderDto>(orderSql))
                .ToDictionary(o => o.Id);

            var details = await connection.QueryAsync<PurchaseOrderDetailDto>(detailSql);
            var histories = await connection.QueryAsync<PurchaseOrderHistoryDto>(historySql);

            foreach (var d in details)
            {
                if (orders.TryGetValue(d.OrderId, out var po))
                    po.Details.Add(d);
            }

            foreach (var h in histories)
            {
                if (orders.TryGetValue(h.OrderId, out var po))
                    po.HistoryDtos.Add(h);
            }

            return orders.Values.ToList();
        }
    }

}
