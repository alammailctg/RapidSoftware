namespace RapidEFCoreProject.Features.ViewModels
{
    public class SizeMasterView
    {
        public int Id { get; set; }
        public int LanguageId { get; set; }
         
        public int StatusTypeId { get; set; }
        public string Code { get; set; } = null!;
        public string Name { get; set; } = null!;
        public bool IsDefault { get; set; }
        public bool IsDraft { get; set; }
         
        public string LanguageName { get; set; } = null!;
        public string StatusTypeName { get; set; } = null!;

        public List<SizeHistoryView> SizeHistories { get; set; } = new();
    }
}
