using Microsoft.EntityFrameworkCore;
using RapidEFCoreProject.Features.DataAccess.RepositoryInterface;
using RapidEFCoreProject.Features.DomainModel.PurchaseOrders;

namespace RapidEFCoreProject.Features.DataAccess.Repositories
{
    public class PurchaseOrderRepository : GenericRepository<PurchaseOrder>, IPurchaseOrderRepository
    {
        public PurchaseOrderRepository(RapidEFCoreDbContext context) : base(context)
        {
        }

        public async Task<bool> UpdatePurchaseOrderAsync(int id, PurchaseOrder updatedEntity)
        {
            var existingEntity = await _context.PurchaseOrders
                .Include(p => p.PurchaseOrderDetails)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (existingEntity == null)
                return false;

            _context.Entry(existingEntity).CurrentValues.SetValues(updatedEntity);

            foreach (var detail in updatedEntity.PurchaseOrderDetails!)
            {
                var existingDetail = existingEntity.PurchaseOrderDetails!
                    .FirstOrDefault(d => d.Id == detail.Id);

                if (existingDetail != null)
                {
                    _context.Entry(existingDetail).CurrentValues.SetValues(detail);
                }
                else
                {
                    existingEntity.PurchaseOrderDetails!.Add(detail);
                }
            }
            return true;
        }
    }
}
