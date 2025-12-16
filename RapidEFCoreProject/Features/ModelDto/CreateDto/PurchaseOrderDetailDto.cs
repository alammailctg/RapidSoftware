namespace RapidEFCoreProject.Features.ModelDto.CreateDto
{
    public class PurchaseOrderDetailDto
    {
        public int ItemId { get; set; }
        public short UnitId { get; set; }
        public decimal Qty { get; set; }
        public decimal Cost { get; set; }
        public decimal Amount { get; set; }
        public byte OrderType { get; set; }
        public byte ActionTypeId { get; set; }
        public int ActionBy { get; set; }
        public string Browser { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string DeviceIP { get; set; } = string.Empty;
        public string DeviceName { get; set; } = string.Empty;
        public string MapURL { get; set; } = string.Empty;
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public byte? ExportMediaId { get; set; }
        public string? ExportMediaType { get; set; }
        public string? ExportMediaURL { get; set; }
    }

}
