using MediatR;
using RapidEFCoreProject.Features.Messagings;

namespace RapidEFCoreProject.Features.CommandQuery.Queries
{
    public class GetAllSizeHistoryQuery:IRequest<GetAllSizeHistoryResponse>
    {
    }
}
