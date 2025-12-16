using Microsoft.EntityFrameworkCore.Migrations;
using RapidEFCoreProject.Features.DataAccess.RepositoryInterface;
using RapidEFCoreProject.Features.DomainModel;

namespace RapidEFCoreProject.Features.DataAccess.Repositories
{
    public class SizeHistoryRepository:GenericRepository<SizeHistory>, ISizeHistoryRepository
    {
        public SizeHistoryRepository(RapidEFCoreDbContext context):base(context)
        {
            
        }
    }
}
