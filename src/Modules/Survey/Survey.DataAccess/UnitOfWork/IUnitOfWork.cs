using Microsoft.EntityFrameworkCore.Storage;

namespace Survey.DataAccess.UnitOfWork;

public interface IUnitOfWork : IDisposable
{
    Task<int> CommitAsync(CancellationToken cancellationToken);
    Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken);
}