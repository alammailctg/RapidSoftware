using MediatR;
using RapidEFCoreProject.Features.Messagings;

namespace RapidEFCoreProject.Features.CommandQuery.Queries
{
    public class GetBySizeHistoryQuery : IRequest<GetSizeHistoryResponse>
    {
        public int Id { get; set; }
        public GetBySizeHistoryQuery(int id)
        {
            Id = id;
        }
    }
}