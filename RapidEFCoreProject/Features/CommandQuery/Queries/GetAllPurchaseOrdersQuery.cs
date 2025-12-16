using MediatR;
using RapidEFCoreProject.Features.ModelDto.GetAllDto;

namespace RapidEFCoreProject.Features.CommandQuery.Queries
{
    public class GetAllPurchaseOrdersQuery : IRequest<List<PurchaseOrderDto>>
    {
    }

}
