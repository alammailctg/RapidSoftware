namespace RapidEFCoreProject.Features.DomainModel
{
    public class SizeMaster
    {
        public SizeMaster()
        {
            
        }

        public SizeMaster(int languageId,int statusTypeId,string code,string name,bool isDefault,bool isDraft)
        {
            LanguageId = languageId;
            StatusTypeId = statusTypeId;
            Code = code;
            Name = name;
            IsDefault = isDefault;
            IsDraft = isDraft;
            SizeHistories = new List<SizeHistory>();
        }
        public int Id { get; set; }
        public int LanguageId { get; set; }
        public int StatusTypeId { get; set; }

        public string Code { get; set; } = null!;
        public string Name { get; set; } = null!;

        public bool IsDefault { get; set; }
        public bool IsDraft { get; set; }

        // Navigation
        public Language Language { get; set; } = null!;
        public StatusType StatusType { get; set; } = null!;
        public List<SizeHistory>? SizeHistories { get; set; } 

        public void AddSizeHistory(int actionTypeId, int actionBy, string browser, string location,
         string deviceIP, string deviceName, string locationUrl, decimal latitude, decimal longitude,
         string? exportTypeId = null, string? exportTo = null, string? sourceURL = null)
        {
            if (SizeHistories == null)
                SizeHistories = new List<SizeHistory>();

            var history = SizeHistoryFactory.Create(
                size: this,
                actionTypeId: actionTypeId,
                actionBy: actionBy,
                browser: browser,
                location: location,
                deviceIP: deviceIP,
                deviceName: deviceName,
                locationUrl: locationUrl,
                latitude: latitude,
                longitude: longitude,
                exportTypeId: exportTypeId,
                exportTo: exportTo,
                sourceURL: sourceURL
            );

            SizeHistories.Add(history);
        }

    }
}
