using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using System.Linq;
using RapidEFCoreProject.Features.DataAccess.RepositoryInterface;
using RapidEFCoreProject.Features.DomainModel.PurchaseOrders;

namespace RapidEFCoreProject.Features.DataAccess.Repositories
{
    public class GenericRepository<T> :  IGenericRepository<T> where T : class
    {
        protected readonly RapidEFCoreDbContext _context;
        private readonly DbSet<T> _dbSet;

        public GenericRepository(RapidEFCoreDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        public async Task AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task AddRangeAsync(IEnumerable<T> entities)
        {
            await _dbSet.AddRangeAsync(entities);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(T entity)
        {
            _dbSet.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task RemoveAsync(T entity)
        {
            _dbSet.Remove(entity);
            await _context.SaveChangesAsync();
        }

        public async Task RemoveRangeAsync(IEnumerable<T> entities)
        {
            _dbSet.RemoveRange(entities);
            await _context.SaveChangesAsync();
        }

        public async Task<T?> GetByIdAsync(int id)
        {
            return await _dbSet.FindAsync(id);
        }

        public async Task<T?> GetByIdAsync(short id)
        {
            return await _dbSet.FindAsync(id);
        }
        
        public async Task<T?> GetByIdAsync(int id, params Expression<Func<T, object>>[] includes)
        {
            IQueryable<T> query = _dbSet;

            foreach (var include in includes)
                query = query.Include(include);

            return await query.FirstOrDefaultAsync(e => EF.Property<int>(e, "Id") == id);
        }

        public async Task<T?> GetByStringAsync(Expression<Func<T, bool>> predicate)
        {
            return await _dbSet.FirstOrDefaultAsync(predicate);
        }

        public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate)
        {
            return await _dbSet.Where(predicate).ToListAsync();
        }

        public async Task<IEnumerable<T>> FindAllAsync()
        {
            return await _dbSet.ToListAsync();
        }

        public async Task<IEnumerable<T>> SearchAsync(Func<T, bool> predicate)
        {
            return await Task.FromResult(_dbSet.AsEnumerable().Where(predicate));
        }

        public async Task<List<T>> GetListByIdAsync(int id)
        {
            var entityType = typeof(T);
            var property = entityType.GetProperty("UserId");

            if (property == null)
                throw new InvalidOperationException($"Entity {entityType.Name} does not contain a 'UserId' property.");

            return await Task.FromResult(_dbSet.AsEnumerable().Where(e => (int)property.GetValue(e)! == id).ToList());
        }

        public Task<IQueryable<T?>> GetAllAsync(Func<IQueryable<T>, IIncludableQueryable<T, object>>? include = null)
        {
            IQueryable<T?> query = _dbSet;

            if (include != null)
                query = include(_dbSet).Cast<T?>();

            return Task.FromResult(query);
        }

        public Task<IQueryable<T?>> GetAllAsync(
            Expression<Func<T, bool>>? filter = null,
            Func<IQueryable<T>, IIncludableQueryable<T, object>>? include = null)
        {
            IQueryable<T?> query = _dbSet;

            if (filter != null)
                query = query.Where(filter!);

            if (include != null)
                query = include(_dbSet).Cast<T?>();

            return Task.FromResult(query);
        }

        public Task<IQueryable<T>> GetDeepNestedAllAsync(params Expression<Func<T, object>>[] includes)
        {
            IQueryable<T> query = _dbSet;

            foreach (var include in includes)
            {
                string path = GetIncludePath(include);
                query = query.Include(path);
            }

            return Task.FromResult(query);
        }

        private string GetIncludePath(Expression<Func<T, object>> includeExpression)
        {
            if (includeExpression.Body is MemberExpression memberExpression)
                return memberExpression.ToString().Substring(2);
            else if (includeExpression.Body is UnaryExpression unaryExpression && unaryExpression.Operand is MemberExpression unaryMember)
                return unaryMember.ToString().Substring(2);

            throw new ArgumentException("Invalid include expression");
        }

        public async Task<bool> UpdateAsync(int id, T updatedEntity, params Expression<Func<T, object>>[] includes)
        {
            IQueryable<T> query = _dbSet;

            foreach (var include in includes)
                query = query.Include(include);

            var existingEntity = await query.FirstOrDefaultAsync(e => EF.Property<int>(e, "Id") == id);
            if (existingEntity == null)
                return false;

            _context.Entry(existingEntity).CurrentValues.SetValues(updatedEntity);

            foreach (var nav in _context.Entry(existingEntity).Collections)
            {
                var newCollection = _context.Entry(updatedEntity).Collection(nav.Metadata.Name).CurrentValue;
                if (newCollection != null)
                    nav.CurrentValue = newCollection;
            }

            await _context.SaveChangesAsync();
            return true;
        }

        

    }
}
