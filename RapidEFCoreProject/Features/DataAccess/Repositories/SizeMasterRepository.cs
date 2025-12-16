using RapidEFCoreProject.Features.DataAccess.RepositoryInterface;
using RapidEFCoreProject.Features.DomainModel;
using System.Drawing;

namespace RapidEFCoreProject.Features.DataAccess.Repositories
{
    public class SizeMasterRepository:GenericRepository<SizeMaster>, ISizeMasterRepository
    {
        public SizeMasterRepository(RapidEFCoreDbContext context):base(context)
        {
            
        }
    }
}
