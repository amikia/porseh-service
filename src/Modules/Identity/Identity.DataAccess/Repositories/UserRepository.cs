using Shared.Infrastructure.Identity.Context;
using Shared.Infrastructure.Identity.Models;
using SharedKernel.GenericRepositories;

namespace Identity.DataAccess.Repositories;

public interface IUserRepository : IRepository<User, Guid>
{
}
public class UserRepository : Repository<User, IdentityDbContext, Guid>, IUserRepository
{
    public UserRepository(IdentityDbContext context) : base(context)
    {
    }
}
