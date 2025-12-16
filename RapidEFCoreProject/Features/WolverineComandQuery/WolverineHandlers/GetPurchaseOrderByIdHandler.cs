using Dapper;
using Microsoft.Data.SqlClient;
using RapidEFCoreProject.Features.DataAccess;
using RapidEFCoreProject.Features.ModelDto.GetAllDto;
using RapidEFCoreProject.Features.WolverineComandQuery.Queries;

namespace RapidEFCoreProject.Features.WolverineComandQuery.WolverineHandlers
{
    public class GetPurchaseOrderByIdHandler : DapperBaseConnection
    {
        public GetPurchaseOrderByIdHandler(IConfiguration configuration)
            : base(configuration)
        {
        }

        public async Task<PurchaseOrderDto?> Handle(GetPurchaseOrderByIdQuery request, CancellationToken cancellationToken)
        {
            using var connection = (SqlConnection)CreateConnection();
            await connection.OpenAsync(cancellationToken);

            var orderSql = """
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
            WHERE Id = @Id;
            """;

            var detailSql = """
            SELECT
                Id,
                OrderId,
                ItemId,
                UnitId,
                Qty,
                Cost,
                Amount
            FROM PurchaseOrderDetails
            WHERE OrderId = @Id;
            """;

            var historySql = """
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
            WHERE OrderId = @Id
            ORDER BY ActionAt;
            """;

            var order = await connection.QuerySingleOrDefaultAsync<PurchaseOrderDto>(orderSql, new { request.Id });
            if (order == null) return null;

            var details = (await connection.QueryAsync<PurchaseOrderDetailDto>(detailSql, new { request.Id })).ToList();
            var histories = (await connection.QueryAsync<PurchaseOrderHistoryDto>(historySql, new { request.Id })).ToList();

            order.Details = details;
            order.HistoryDtos = histories;

            return order;
        }
    }
}
