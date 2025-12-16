namespace RapidEFCoreProject.Features.ModelDto.CreateDto
{
    public class PurchaseOrderHistoryDto
    {
        public int ItemId { get; set; }
        public short UnitId { get; set; }
        public byte OrderType { get; set; }
        public byte ActionTypeId { get; set; }
        public int ActionBy { get; set; }
        public string Browser { get; set; } = null!;
        public string Location { get; set; } = null!;
        public string DeviceIP { get; set; } = null!;
        public string DeviceName { get; set; } = null!;
        public string MapURL { get; set; } = null!;
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }

        public byte? ExportMediaId { get; set; }
        public string? ExportMediaType { get; set; }
        public string? ExportMediaURL { get; set; }
    }
}
