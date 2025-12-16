namespace RapidEFCoreProject.Features.DomainModel.PurchaseOrders
{
    public static class PurchaseOrderDetailFactory
    {
        public static PurchaseOrderDetail Create(
        PurchaseOrder order,
        Item item,
        Unit unit,
        decimal qty,
        decimal cost,
        decimal amount)
        {
            return new PurchaseOrderDetail(order, item, unit, qty, cost, amount);
        }
    }

}
