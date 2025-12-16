using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace RapidEFCoreProject.Features.DataAccess.RepositoryInterface
{
    public interface IGenericRepository<T> where T : class
    {
        Task AddAsync(T entity);
        Task AddRangeAsync(IEnumerable<T> entities);
        Task<IEnumerable<T>> FindAllAsync();
        Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);
        Task<IQueryable<T?>> GetAllAsync(Expression<Func<T, bool>>? filter = null, Func<IQueryable<T>, IIncludableQueryable<T, object>>? include = null);
        Task<IQueryable<T?>> GetAllAsync(Func<IQueryable<T>, IIncludableQueryable<T, object>>? include = null);
        Task<T?> GetByIdAsync(int id);
        Task<T?> GetByIdAsync(short id);
        Task<T?> GetByIdAsync(int id, params Expression<Func<T, object>>[] includes);
        Task<T?> GetByStringAsync(Expression<Func<T, bool>> predicate);
        Task<IQueryable<T>> GetDeepNestedAllAsync(params Expression<Func<T, object>>[] includes);
        Task<List<T>> GetListByIdAsync(int id);
        Task RemoveAsync(T entity);
        Task RemoveRangeAsync(IEnumerable<T> entities);
        Task<IEnumerable<T>> SearchAsync(Func<T, bool> predicate);
        Task<bool> UpdateAsync(int id, T updatedEntity, params Expression<Func<T, object>>[] includes);
        Task UpdateAsync(T entity);
    }
}