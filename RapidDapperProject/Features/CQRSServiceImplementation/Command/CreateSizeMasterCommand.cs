using MediatR;
using RapidDapperProject.Features.DTOs;

namespace RapidDapperProject.Features.CQRSServiceImplementation.Command
{
    public class CreateSizeMasterCommand : IRequest<int>
    {
        public int LanguageId { get; set; }
        public int StatusTypeId { get; set; }
        public string Code { get; set; } = null!;
        public string Name { get; set; } = null!;
        public bool IsDefault { get; set; }
        public bool IsDraft { get; set; }

        public CreateSizeHistoryDto History { get; set; } = null!;
    }
}
