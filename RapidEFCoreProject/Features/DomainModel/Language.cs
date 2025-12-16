using System.Drawing;

namespace RapidEFCoreProject.Features.DomainModel
{
    public class Language
    {
        public int Id { get; set; }
        public string Code { get; set; } = null!;
        public string Name { get; set; } = null!;
        public bool IsDefault { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }

        // Navigation
        public List<SizeMaster>? Sizes { get; set; } 
    }
}
