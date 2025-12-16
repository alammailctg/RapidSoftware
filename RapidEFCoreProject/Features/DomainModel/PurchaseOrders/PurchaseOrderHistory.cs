namespace RapidEFCoreProject.Features.DomainModel.PurchaseOrders
{
    public class PurchaseOrderHistory
    {
        public PurchaseOrderHistory()
        {
            
        }
        public int Id { get; set; }
        public int OrderId { get; set; }
        public byte OrderType { get; set; }
        public int SupplierId { get; set; }
        public int ItemId { get; set; }
        public short UnitId { get; set; }
        public string DocumentNumber { get; set; } = null!;
        public DateTime DocumentDate { get; set; }
        public string OrderNumber { get; set; } = null!;
        public DateTime OrderDate { get; set; }
        public string? Notes { get; set; }
        public decimal Subtotal { get; set; }
        public decimal Discount { get; set; }
        public decimal NetTotal { get; set; }
        public decimal Qty { get; set; }
        public decimal Cost { get; set; }
        public decimal Amount { get; set; }
        public byte? ExportMediaId { get; set; }
        public string? ExportMediaType { get; set; }
        public string? ExportMediaURL { get; set; }
        public string Browser { get; set; } = null!;
        public string Location { get; set; } = null!;
        public string DeviceIP { get; set; } = null!;
        public string MapURL { get; set; } = null!;
        public string DeviceName { get; set; } = null!;
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public byte ActionTypeId { get; set; }
        public int ActionBy { get; set; }
        public DateTime ActionAt { get; set; }

        public PurchaseOrderHistory(PurchaseOrder purchaseOrder, Supplier supplier, Unit unit, Item? item,  byte orderType,
        decimal qty, decimal cost, decimal amount, byte actionTypeId, int actionBy, string browser, string location,
        string deviceIP, string deviceName, string mapURL, decimal latitude, decimal longitude, byte? exportMediaId = null,
        string? exportMediaType = null, string? exportMediaURL = null)
        {
            PurchaseOrder = purchaseOrder;
            Supplier = supplier;
            Unit = unit;
            Item = item;
            SupplierId = supplier.Id;
            UnitId = unit.Id;
            ItemId = item?.Id ?? 0;

            OrderType = orderType;

            DocumentNumber = purchaseOrder.DocumentNumber;
            DocumentDate = purchaseOrder.DocumentDate;
            OrderNumber = purchaseOrder.OrderNumber;
            OrderDate = purchaseOrder.OrderDate;
            Notes = purchaseOrder.Notes;

            Subtotal = purchaseOrder.Subtotal;
            Discount = purchaseOrder.Discount;
            NetTotal = purchaseOrder.NetTotal;

            Qty = qty;
            Cost = cost;
            Amount = amount;

            ExportMediaId = exportMediaId;
            ExportMediaType = exportMediaType;
            ExportMediaURL = exportMediaURL;

            Browser = browser;
            Location = location;
            DeviceIP = deviceIP;
            DeviceName = deviceName;
            MapURL = mapURL;
            Latitude = latitude;
            Longitude = longitude;

            ActionTypeId = actionTypeId;
            ActionBy = actionBy;
            ActionAt = DateTime.UtcNow;
        }

        public PurchaseOrder PurchaseOrder { get; set; } = null!;
        public Supplier Supplier { get; set; } = null!;
        public Unit Unit { get; set; } = null!;
        public Item? Item { get; set; }
    }
}
