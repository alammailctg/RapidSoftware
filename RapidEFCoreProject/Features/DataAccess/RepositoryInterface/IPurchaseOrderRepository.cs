using RapidEFCoreProject.Features.DomainModel.PurchaseOrders;

namespace RapidEFCoreProject.Features.DataAccess.RepositoryInterface
{
    public interface IPurchaseOrderRepository : IGenericRepository<PurchaseOrder>
    {
        Task<bool> UpdatePurchaseOrderAsync(int id, PurchaseOrder updatedEntity);
    }

}
