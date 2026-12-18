using System.Linq.Expressions;

namespace SharedKernel.GenericRepositories;

public interface IRepository<TEntity, TKey> where TEntity : class
{
    Task<TEntity?> GetAsync(TKey id, CancellationToken cancellationToken);
    Task<TEntity> SafeGetAsync(TKey id, CancellationToken cancellationToken);
    Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken cancellationToken);
    Task<IEnumerable<TEntity>> SafeGetAllAsync(CancellationToken cancellationToken);
    Task<IQueryable<TEntity>> GetQueryableAsync(CancellationToken cancellationToken);
    Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken);
    Task<TEntity?> LastOrDefaultAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken);
    Task<int> CountAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken);
    Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken);

    Task<TEntity> AddAsync(TEntity entity, CancellationToken cancellationToken);
    Task AddRangeAsync(IEnumerable<TEntity> entities, CancellationToken cancellationToken);
    Task DeleteAsync(TEntity entity, CancellationToken cancellationToken);
    Task DeleteRangeAsync(IEnumerable<TEntity> entities, CancellationToken cancellationToken);
    Task DeleteMultipleAsync(TKey[] ids, CancellationToken cancellationToken);
}