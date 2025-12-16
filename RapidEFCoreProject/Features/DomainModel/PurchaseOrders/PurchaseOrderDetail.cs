namespace RapidEFCoreProject.Features.DomainModel.PurchaseOrders
{
    public class PurchaseOrderDetail
    {
        public PurchaseOrderDetail()
        {

        }
        public long Id { get; set; }
        public int OrderId { get; set; }
        public int ItemId { get; set; }
        public short UnitId { get; set; }
        public decimal Qty { get; set; }
        public decimal Cost { get; set; }
        public decimal Amount { get; set; }

        public PurchaseOrder PurchaseOrder { get; set; } = null!;
        public Item Item { get; set; } = null!;
        public Unit Unit { get; set; } = null!;

        public PurchaseOrderDetail(PurchaseOrder purchaseOrder, Item item, Unit unit, decimal qty, decimal cost, decimal amount)
        {
            PurchaseOrder = purchaseOrder;
            Item = item;
            Unit = unit;
            ItemId = item.Id;
            UnitId = unit.Id;

            Qty = qty;
            Cost = cost;
            Amount = amount;
        }
    }
}
