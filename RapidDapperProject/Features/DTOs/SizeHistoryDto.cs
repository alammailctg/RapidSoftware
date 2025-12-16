namespace RapidDapperProject.Features.DTOs
{
    public class SizeHistoryDto
    {
        public int Id { get; set; }
        public int SizeId { get; set; }
        public int ActionTypeId { get; set; }
        public string ExportTypeId { get; set; }
        public string ExportTo { get; set; } = null!;
        public string SourceURL { get; set; } = null!;
        public string Code { get; set; } = null!;
        public string Name { get; set; } = null!;
        public bool IsDefault { get; set; }
        public bool IsDraft { get; set; }
        public string Browser { get; set; } = null!;
        public string Location { get; set; } = null!;
        public string DeviceIP { get; set; } = null!;
        public string LocationURL { get; set; } = null!;
        public string DeviceName { get; set; } = null!;
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string ActionBy { get; set; } = null!;
        public DateTime ActionAt { get; set; }
    }
}
