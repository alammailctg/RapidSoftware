namespace RapidEFCoreProject.Features.DataAccess.RepositoryInterface
{
    public interface IUnitOfWork : IDisposable
    {
        int Save();
        Task<int> SaveAsync(CancellationToken cancellationToken = default);
    }
}
