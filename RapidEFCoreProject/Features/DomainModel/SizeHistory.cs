namespace RapidEFCoreProject.Features.DomainModel
{
    public class SizeHistory
    {
        public SizeHistory()
        {
            
        }
        public SizeHistory(int actionTypeId, string? exportTypeId,  string? exportTo, string? sourceURL, 
       string code,string name, bool isDefault, bool isDraft, string browser, string location, string deviceIP, 
       string locationURL, string deviceName, decimal latitude, decimal longitude, int actionBy,  
       DateTime actionAt, SizeMaster size)
        {
            SizeId = size.Id;
            ActionTypeId = actionTypeId;
            ExportTypeId = exportTypeId;
            ExportTo = exportTo;
            SourceURL = sourceURL;
            Code = code;
            Name = name;
            IsDefault = isDefault;
            IsDraft = isDraft;
            Browser = browser;
            Location = location;
            DeviceIP = deviceIP;
            LocationURL = locationURL;
            DeviceName = deviceName;
            Latitude = latitude;
            Longitude = longitude;
            ActionBy = actionBy;
            ActionAt = actionAt;
            Size = size;
        }
        public int Id { get; set; }
        public int SizeId { get; set; }
        public int ActionTypeId { get; set; }

        public string? ExportTypeId { get; set; }
        public string? ExportTo { get; set; }
        public string? SourceURL { get; set; }

        public string Code { get; set; } = null!;
        public string Name { get; set; } = null!;

        public bool IsDefault { get; set; }
        public bool IsDraft { get; set; }

        public string Browser { get; set; } = null!;
        public string Location { get; set; } = null!;
        public string DeviceIP { get; set; } = null!;
        public string LocationURL { get; set; } = null!;
        public string DeviceName { get; set; } = null!;

        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }

        public int ActionBy { get; set; }
        public DateTime ActionAt { get; set; }

        // Navigation
        public SizeMaster Size { get; set; } = null!;
    }

}
