namespace RapidDapperProject.Features.DTOs
{
    public class CreateSizeHistoryDto
    {
        public int ActionTypeId { get; set; }
        public string? ExportTypeId { get; set; }
        public string? ExportTo { get; set; }
        public string? SourceURL { get; set; }
        public string? Browser { get; set; }
        public string? Location { get; set; }
        public string? DeviceIP { get; set; }
        public string? LocationURL { get; set; }
        public string? DeviceName { get; set; }
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
        public int ActionBy { get; set; }
    }


}
