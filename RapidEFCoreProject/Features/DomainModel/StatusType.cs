using System.Drawing;

namespace RapidEFCoreProject.Features.DomainModel
{
    public class StatusType
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }

        // Navigation
        public List<SizeMaster>? Sizes { get; set; } 
    }
}
