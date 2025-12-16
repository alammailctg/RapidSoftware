using RapidEFCoreProject.Features.DataAccess.RepositoryInterface;
using RapidEFCoreProject.Features.DomainModel.PurchaseOrders;

namespace RapidEFCoreProject.Features.DataAccess.Repositories
{
    public class PurchaseOrderDetailRepository : GenericRepository<PurchaseOrderDetail>, IPurchaseOrderDetailRepository
    {
        public PurchaseOrderDetailRepository(RapidEFCoreDbContext context) : base(context)
        {
        }
    }
}
