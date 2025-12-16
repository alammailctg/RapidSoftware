using RapidEFCoreProject.Features.DataAccess.RepositoryInterface;

namespace RapidEFCoreProject.Features.DataAccess.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly RapidEFCoreDbContext _context;

        public UnitOfWork(RapidEFCoreDbContext context)
        {
            _context = context;
        }

        public int Save()
        {
            return _context.SaveChanges();
        }

        public async Task<int> SaveAsync(CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }

        public void Dispose()
        {
            _context.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
