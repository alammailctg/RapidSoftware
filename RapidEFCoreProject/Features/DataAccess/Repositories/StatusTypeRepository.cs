using RapidEFCoreProject.Features.DataAccess.RepositoryInterface;
using RapidEFCoreProject.Features.DomainModel;

namespace RapidEFCoreProject.Features.DataAccess.Repositories
{
    public class StatusTypeRepository:GenericRepository<StatusType>, IStatusTypeRepository
    {
        public StatusTypeRepository(RapidEFCoreDbContext context):base(context)
        {
            
        }
    }
}
