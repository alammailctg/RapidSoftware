using RapidEFCoreProject.Features.DataAccess.RepositoryInterface;
using RapidEFCoreProject.Features.DomainModel;

namespace RapidEFCoreProject.Features.DataAccess.Repositories
{
    public class LanguageRepository:GenericRepository<Language>, ILanguageRepository
    {
        public LanguageRepository(RapidEFCoreDbContext context):base(context)
        {
            
        }
    }
}
