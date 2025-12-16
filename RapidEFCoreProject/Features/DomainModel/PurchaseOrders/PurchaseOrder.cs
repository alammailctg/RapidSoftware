namespace RapidEFCoreProject.Features.DomainModel.PurchaseOrders
{
    public class PurchaseOrder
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

        public Tenant Tenant { get; set; } = null!;
        public Supplier Supplier { get; set; } = null!;
        public List<PurchaseOrderDetail>? PurchaseOrderDetails { get; set; }
        public List<PurchaseOrderHistory>? Histories { get; set; }

        public PurchaseOrderHistory AddPurchaseOrderHistory(Supplier supplier, Item item, Unit unit, byte orderType, decimal qty, decimal cost, decimal amount, byte actionTypeId, int actionBy, string browser,
            string location, string deviceIP, string deviceName, string mapURL, decimal latitude, decimal longitude,
            byte? exportMediaId = null, string? exportMediaType = null, string? exportMediaURL = null)
        {
            if (Histories == null)
                Histories = new List<PurchaseOrderHistory>();
            var history = PurchaseOrderHistoryFactory.Create(
                order: this,
                supplier: supplier,
                item: item,
                unit: unit,
                orderType: orderType,
                qty:qty,
                cost:cost,
                amount:amount,
                actionTypeId: actionTypeId,
                actionBy: actionBy,
                browser: browser,
                location: location,
                deviceIP: deviceIP,
                deviceName: deviceName,
                mapURL: mapURL,
                latitude: latitude,
                longitude: longitude,
                exportMediaId: exportMediaId,
                exportMediaType: exportMediaType,
                exportMediaURL: exportMediaURL
            );

            Histories.Add(history);

            return history;
        }

        public PurchaseOrderDetail AddPurchaseOrderDetail(Item item,Unit unit, decimal qty, decimal cost, decimal amount)
        {
            if (PurchaseOrderDetails == null)
                PurchaseOrderDetails = new List<PurchaseOrderDetail>();
            var detail = PurchaseOrderDetailFactory.Create(
                order: this,
                item: item,
                unit: unit,
                qty: qty,
                cost: cost,
                amount: amount
            );

            PurchaseOrderDetails.Add(detail);
            return detail;
        }
    }
}
