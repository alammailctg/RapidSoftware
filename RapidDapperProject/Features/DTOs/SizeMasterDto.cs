namespace RapidDapperProject.Features.DTOs
{
    public class SizeMasterDto
    {
        public int Id { get; set; }
        public int LanguageId { get; set; }
        public string LanguageName { get; set; } = null!;
        public int StatusTypeId { get; set; }
        public string StatusTypeName { get; set; } = null!;
        public string Code { get; set; } = null!;
        public string Name { get; set; } = null!;
        public bool IsDefault { get; set; }
        public bool IsDraft { get; set; }

        public SizeHistoryDto? History { get; set; }
    }




}
