using Shared.Infrastructure.Identity.Context;
using Shared.Infrastructure.Identity.Models;
using SharedKernel.GenericRepositories;

namespace Identity.DataAccess.Repositories;

public interface IRefreshTokenRepository : IRepository<RefreshToken, Guid>
{
}

public class RefreshTokenRepository : Repository<RefreshToken, IdentityDbContext, Guid>, IRefreshTokenRepository
{
    public RefreshTokenRepository(IdentityDbContext context) : base(context)
    {
    }
}
