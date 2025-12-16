using MediatR;
using RapidEFCoreProject.Features.Messagings;
using RapidEFCoreProject.Features.ViewModels;

namespace RapidEFCoreProject.Features.CommandQuery.Queries
{
    public class GetBySizeMasterQuery : IRequest<GetSizeMasterResponse>
    {
        public int Id { get; set; }

        public GetBySizeMasterQuery(int id)
        {
            Id = id;
        }
    }
}
