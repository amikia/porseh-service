using Microsoft.EntityFrameworkCore;
using Shared.Infrastructure.Identity.Models;

namespace Shared.Infrastructure.Identity.Context;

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

        // Apply only Identity configurations
        builder.ApplyConfiguration(new UserConfiguration());
        builder.ApplyConfiguration(new RoleConfiguration());
        builder.ApplyConfiguration(new UserRoleConfiguration());
        builder.ApplyConfiguration(new RefreshTokenConfiguration());
    }
}