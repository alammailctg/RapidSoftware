using RapidEFCoreProject.Features.DataAccess.RepositoryInterface;
using RapidEFCoreProject.Features.DomainModel.PurchaseOrders;

namespace RapidEFCoreProject.Features.DataAccess.Repositories
{
    public class PurchaseOrderHistoryRepository : GenericRepository<PurchaseOrderHistory>, IPurchaseOrderHistoryRepository
    {
        public PurchaseOrderHistoryRepository(RapidEFCoreDbContext context) : base(context)
        { 
        }
    }
}
