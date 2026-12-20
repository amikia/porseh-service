using Shared.Infrastructure.Identity.Context;
using Shared.Infrastructure.Identity.Models;
using SharedKernel.GenericRepositories;

namespace Identity.DataAccess.Repositories;

public interface IRoleRepository : IRepository<Role, Guid>
{
}

public class RoleRepository : Repository<Role, IdentityDbContext, Guid>, IRoleRepository
{
    public RoleRepository(IdentityDbContext context) : base(context)
    {
    }
}
