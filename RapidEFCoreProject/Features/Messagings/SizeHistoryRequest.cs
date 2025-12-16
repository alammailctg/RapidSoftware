namespace RapidEFCoreProject.Features.Messagings
{
    public class SizeHistoryRequest
    {
        public int ActionTypeId { get; init; }
        public int ActionBy { get; init; }
        public string Browser { get; init; } = null!;
        public string Location { get; init; } = null!;
        public string DeviceIP { get; init; } = null!;
        public string DeviceName { get; init; } = null!;
        public string LocationUrl { get; init; } = null!;
        public decimal Latitude { get; init; }
        public decimal Longitude { get; init; }
        public string? ExportTypeId { get; init; }
        public string? ExportTo { get; init; }
        public string? SourceURL { get; init; }

    }
}
