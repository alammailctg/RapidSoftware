using RapidEFCoreProject.Features.ModelDto.CreateDto;

namespace RapidEFCoreProject.Features.WolverineComandQuery.Commands
{
    public record CreatePurchaseOrderCommand
    {
        public int Id { get; set; }
        public int TenantId { get; init; }
        public byte StatusTypeId { get; init; }
        public byte OrderType { get; init; }
        public int SupplierId { get; init; }
        public string DocumentNumber { get; init; } = null!;
        public DateTime DocumentDate { get; init; }
        public string OrderNumber { get; init; } = null!;
        public DateTime OrderDate { get; init; }
        public string? Notes { get; init; }
        public decimal Subtotal { get; init; }
        public decimal Discount { get; init; }
        public decimal NetTotal { get; init; }
        public List<PurchaseOrderDetailDto> PurchaseOrderDetails { get; init; } = new();
        public List<PurchaseOrderHistoryDto> Histories { get; init; } = new();
    }
}
