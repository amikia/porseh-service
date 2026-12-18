using Microsoft.EntityFrameworkCore;
using SharedKernel.Common;
using System.Linq.Expressions;

namespace SharedKernel.GenericRepositories;

public class Repository<TEntity, TContext, TKey> : IRepository<TEntity, TKey>
    where TEntity : BaseEntity<TKey>
    where TContext : DbContext
    where TKey : struct
{

    private readonly TContext _context;

    public Repository(TContext context)
    {
        _context = context;
    }

    public async Task<TEntity?> GetAsync(TKey id, CancellationToken cancellationToken)
    {
        return await _context.Set<TEntity>()
                             .FindAsync(new object[] { id }, cancellationToken)
                             .ConfigureAwait(false);
    }

    public async Task<TEntity> SafeGetAsync(TKey id, CancellationToken cancellationToken)
    {
        return await _context.Set<TEntity>()
                             .Where(x => !x.IsDeleted)
                             .FirstAsync(x => x.Id.Equals(id), cancellationToken)
                             .ConfigureAwait(false);
    }

    public async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await _context.Set<TEntity>()
                             .ToListAsync(cancellationToken)
                             .ConfigureAwait(false);
    }

    public async Task<IEnumerable<TEntity>> SafeGetAllAsync(CancellationToken cancellationToken)
    {
        return await _context.Set<TEntity>()
                             .Where(x => !x.IsDeleted)
                             .ToListAsync(cancellationToken)
                             .ConfigureAwait(false);
    }

    public async Task<IQueryable<TEntity>> GetQueryableAsync(CancellationToken cancellationToken)
    {
        return _context.Set<TEntity>().AsQueryable();
    }

    public async Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken)
    {
        return await _context.Set<TEntity>()
                             .OrderBy(x => x.Id)
                             .FirstOrDefaultAsync(predicate, cancellationToken)
                             .ConfigureAwait(false);
    }

    public async Task<TEntity?> LastOrDefaultAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken)
    {
        return await _context.Set<TEntity>()
                             .OrderBy(x => x.Id)
                             .LastOrDefaultAsync(predicate, cancellationToken)
                             .ConfigureAwait(false);
    }

    public async Task<int> CountAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken)
    {
        return await _context.Set<TEntity>()
                             .CountAsync(predicate, cancellationToken)
                             .ConfigureAwait(false);
    }

    public async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken)
    {
        return await _context.Set<TEntity>()
                             .AnyAsync(predicate, cancellationToken)
                             .ConfigureAwait(false);
    }

    public async Task<TEntity> AddAsync(TEntity entity, CancellationToken cancellationToken)
    {
        await _context.Set<TEntity>()
                      .AddAsync(entity, cancellationToken)
                      .ConfigureAwait(false);

        return entity;
    }

    public async Task AddRangeAsync(IEnumerable<TEntity> entities, CancellationToken cancellationToken)
    {
        await _context.Set<TEntity>()
                      .AddRangeAsync(entities, cancellationToken)
                      .ConfigureAwait(false);
    }

    public async Task DeleteAsync(TEntity entity, CancellationToken cancellationToken)
    {
        await _context.Set<TEntity>()
                      .Where(x => x.Id.Equals(entity.Id))
                      .ExecuteUpdateAsync(s => 
                          s.SetProperty(x => x.IsDeleted, true)
                           .SetProperty(x => x.DeletedAt, DateTime.Now), 
                          cancellationToken);
    }

    public async Task DeleteRangeAsync(IEnumerable<TEntity> entities, CancellationToken cancellationToken)
    {
        var ids = entities.Select(x => x.Id).ToArray();

        await _context.Set<TEntity>()
                      .Where(x => ids.Contains(x.Id))
                      .ExecuteUpdateAsync(s =>
                          s.SetProperty(x => x.IsDeleted, true)
                           .SetProperty(x => x.UpdatedAt, DateTime.UtcNow),
                          cancellationToken);
    }

    public async Task DeleteMultipleAsync(TKey[] ids, CancellationToken cancellationToken)
    {
        await _context.Set<TEntity>()
                      .Where(x => ids.Contains(x.Id))
                      .ExecuteUpdateAsync(s =>
                          s.SetProperty(x => x.IsDeleted, true)
                           .SetProperty(x => x.UpdatedAt, DateTime.UtcNow),
                          cancellationToken);
    }
}