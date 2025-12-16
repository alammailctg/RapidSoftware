using RapidEFCoreProject.Features.ViewModels;

namespace RapidEFCoreProject.Features.Messagings
{
    public class GetAllSizeHistoryResponse
    {
        public IEnumerable<SizeHistoryView>? SizeHistories { get; set; }
    }
}
