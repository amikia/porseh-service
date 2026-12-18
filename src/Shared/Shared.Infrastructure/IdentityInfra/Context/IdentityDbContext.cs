using Microsoft.EntityFrameworkCore;
using Shared.Infrastructure.IdentityInfra.Models;

namespace Shared.Infrastructure.IdentityInfra.Context;

public class IdentityDbContext(DbContextOptions<IdentityDbContext> options) : DbContext(options)
{

    public DbSet<RefreshToken> RefreshTokens { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Role> Roles { get; set; }
    public DbSet<UserRole> UserRoles { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.HasDefaultSchema("IDENTITY");

        builder.ApplyConfigurationsFromAssembly(typeof(IdentityDbContext).Assembly);
    }
}