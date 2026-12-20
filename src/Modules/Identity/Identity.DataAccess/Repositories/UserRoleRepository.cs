using Shared.Infrastructure.Identity.Context;
using Shared.Infrastructure.Identity.Models;
using SharedKernel.GenericRepositories;

namespace Identity.DataAccess.Repositories;

public interface IUserRoleRepository : IRepository<UserRole, Guid>
{
}

public class UserRoleRepository : Repository<UserRole, IdentityDbContext, Guid>, IUserRoleRepository
{
    public UserRoleRepository(IdentityDbContext context) : base(context)
    {
    }
}