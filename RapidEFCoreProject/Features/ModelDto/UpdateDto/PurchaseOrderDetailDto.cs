namespace RapidEFCoreProject.Features.ModelDto.UpdateDto
{
    public class PurchaseOrderDetailDto
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public int ItemId { get; set; }
        public short UnitId { get; set; }
        public decimal Qty { get; set; }
        public decimal Cost { get; set; }
        public decimal Amount { get; set; }
        public byte OrderType { get; set; }
        public int SupplierId { get; set; }
        public string? DocumentNumber { get; set; }
        public DateTime DocumentDate { get; set; }
        public string? OrderNumber { get; set; }
        public DateTime OrderDate { get; set; }
        public string? Notes { get; set; }
        public decimal Subtotal { get; set; }
        public decimal Discount { get; set; }
        public decimal NetTotal { get; set; }
        public string? Browser { get; set; }
        public string? Location { get; set; }
        public string? DeviceIP { get; set; }
        public string? MapURL { get; set; }
        public string? DeviceName { get; set; }
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public byte ActionTypeId { get; set; }
        public int ActionBy { get; set; }
        public DateTime ActionAt { get; set; }
        public byte? ExportMediaId { get; set; }
        public string? ExportMediaType { get; set; }
        public string? ExportMediaURL { get; set; }
    }

}
