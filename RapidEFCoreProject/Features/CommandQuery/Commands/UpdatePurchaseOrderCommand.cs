using MediatR;
using RapidEFCoreProject.Features.ModelDto.UpdateDto;


namespace RapidEFCoreProject.Features.CommandQuery.Commands
{
    public class UpdatePurchaseOrderCommand : IRequest<int>
    {
        public int Id { get; set; }
        public int TenantId { get; set; }
        public byte StatusTypeId { get; set; }
        public byte OrderType { get; set; }
        public int SupplierId { get; set; }
        public string DocumentNumber { get; set; } = null!;
        public DateTime DocumentDate { get; set; }
        public string OrderNumber { get; set; } = null!;
        public DateTime OrderDate { get; set; }
        public string? Notes { get; set; }
        public decimal Subtotal { get; set; }
        public decimal Discount { get; set; }
        public decimal NetTotal { get; set; }

        public List<PurchaseOrderDetailDto> PurchaseOrderDetails { get; set; } = new();
        
    }
}
