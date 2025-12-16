namespace RapidEFCoreProject.Features.DomainModel
{
    public class SizeHistoryFactory
    {
        public static SizeHistory Create(SizeMaster size, int actionTypeId, int actionBy, string browser, 
         string location, string deviceIP, string deviceName, string locationUrl, decimal latitude, decimal longitude,
         string? exportTypeId = null, string? exportTo = null, string? sourceURL = null)
        {
            return new SizeHistory
            {
                Size = size,
                ActionTypeId = actionTypeId,
                Code = size.Code,
                Name = size.Name,
                IsDefault = size.IsDefault,
                IsDraft = size.IsDraft,
                Browser = browser,
                Location = location,
                DeviceIP = deviceIP,
                DeviceName = deviceName,
                LocationURL = locationUrl,
                Latitude = latitude,
                Longitude = longitude,
                ExportTypeId = exportTypeId,
                ExportTo = exportTo,
                SourceURL = sourceURL,
                ActionBy = actionBy,
                ActionAt = DateTime.UtcNow
            };
        }

    }

}
