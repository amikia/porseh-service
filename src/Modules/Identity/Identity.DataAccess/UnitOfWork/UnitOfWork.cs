using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Shared.Infrastructure.IdentityInfra.Context;
using SharedKernel.Common;

namespace Identity.DataAccess.UnitOfWork;

public class UnitOfWork : IUnitOfWork
{


    private readonly IdentityDbContext _context;

    public UnitOfWork
        (
            IdentityDbContext context
        )
    {
        _context = context;
    }

    public async Task<int> CommitAsync(CancellationToken cancesllationToken)
    {
        try
        {
            var entries = _context.ChangeTracker
                .Entries()
                .Where(e => e.Entity is TheBaseEntity && (e.State == EntityState.Added || e.State == EntityState.Modified));

            var currentUser = await _userService.GetCurrentUserNameAsync(cancellationToken);

            foreach (var entityEntry in entries)
            {
                ((TheBaseEntity)entityEntry.Entity).UpdatedAt = DateTime.Now;
                ((TheBaseEntity)entityEntry.Entity).UpdatedBy = currentUser;

                if (entityEntry.State == EntityState.Added)
                {
                    ((TheBaseEntity)entityEntry.Entity).CreatedAt = DateTime.Now;
                    ((TheBaseEntity)entityEntry.Entity).CreatedBy = currentUser;
                }
            }
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }

    public async Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken)
    {
        return await _context.Database.BeginTransactionAsync(cancellationToken);
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}