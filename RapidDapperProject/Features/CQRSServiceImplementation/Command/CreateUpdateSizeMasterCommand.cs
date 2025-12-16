using MediatR;
using RapidDapperProject.Features.DTOs;

namespace RapidDapperProject.Features.CQRSServiceImplementation.Command
{
    public class CreateUpdateSizeMasterCommand : IRequest<int>
    {
        public int Id { get; set; }   // 0 = Create, >0 = Update

        public int LanguageId { get; set; }
        public int StatusTypeId { get; set; }

        public string Code { get; set; } = null!;
        public string Name { get; set; } = null!;

        public bool IsDefault { get; set; }
        public bool IsDraft { get; set; }

        public CreateSizeHistoryDto History { get; set; } = null!;
    }

}
