namespace RapidEFCoreProject.Features.ViewModels
{
    public class SizeHistoryView
    {
        public int Id { get; set; }
        public int ActionTypeId { get; set; }
        public int ActionBy { get; set; }
        public string Browser { get; set; } = null!;
        public string Location { get; set; } = null!;
        public string DeviceIP { get; set; } = null!;
        public string DeviceName { get; set; } = null!;
        public string LocationUrl { get; set; } = null!;
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public string? ExportTypeId { get; set; }
        public string? ExportTo { get; set; }
        public string? SourceURL { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
