using RapidEFCoreProject.Features.ViewModels;

namespace RapidEFCoreProject.Features.Messagings
{
    public class GetAllSizeMasterResponse
    {
        public IEnumerable<SizeMasterView>? SizeMasters { get; set; }
    }
}
