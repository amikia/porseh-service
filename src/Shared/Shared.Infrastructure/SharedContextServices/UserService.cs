using Dapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Shared.Infrastructure.IdentityInfra.Context;
using SharedKernel.Exceptions;
using System.Security.Claims;

namespace Shared.Infrastructure.SharedContextServices;

public interface IUserService
{
    Task<string> GetCurrentUserNameAsync(CancellationToken cancellationToken);
}

public class UserService(IdentityDbContext identityDbContext, IHttpContextAccessor httpContextAccessor) : IUserService
{
    private readonly IdentityDbContext _identityDbContext = identityDbContext;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

    public async Task<string> GetCurrentUserNameAsync(CancellationToken cancellationToken)
    {
        var claims = _httpContextAccessor?.HttpContext?.User.Claims.ToList();

        if (claims is null || !claims.Any(x => x.Type == ClaimTypes.NameIdentifier))
        {
            throw new UnauthorizedException();
        }

        if (claims.Count > 0)
        {
            var userId = claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier).Value;

            if (userId == null) { return string.Empty; }

            var currentUserName = await _identityDbContext.Users
                .Where(x => x.Id.ToString() == userId && !x.IsDeleted)
                .Select(x => x.UserName)
                .FirstOrDefaultAsync(cancellationToken);

            return currentUserName;
        }

        return string.Empty;
    }
}
