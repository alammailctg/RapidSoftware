namespace RapidEFCoreProject.Features.DomainModel.PurchaseOrders
{
    public class Unit
    {
        public short Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }

        public List<PurchaseOrderDetail>? PurchaseOrderDetails { get; set; } 
        public List<PurchaseOrderHistory>? PurchaseOrderHistories { get; set; } 
    }
}
