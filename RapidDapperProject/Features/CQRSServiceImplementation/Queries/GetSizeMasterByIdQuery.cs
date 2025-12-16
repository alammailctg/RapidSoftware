using MediatR;
using RapidDapperProject.Features.DTOs;

namespace RapidDapperProject.Features.CQRSServiceImplementation.Queries
{
    public class GetSizeMasterByIdQuery : IRequest<SizeMasterDto>
    {
        public int Id { get; set; }
    }
}
