using RapidEFCoreProject.Features.DataAccess.RepositoryInterface;
using RapidEFCoreProject.Features.DomainModel.PurchaseOrders;

namespace RapidEFCoreProject.Features.DataAccess.Repositories
{
    public class UnitRepository : GenericRepository<Unit>, IUnitRepository
    {
        public UnitRepository(RapidEFCoreDbContext context) : base(context)
        {
        }
    }
}
