using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MuaChungKhum.Domain.Entities;

namespace MuaChungKhum.Infrastructure.Data;

// This DbContext is kept for backward compatibility but may be deprecated in favor of MongoDbContext
public class AppDbContext : IdentityDbContext<User, IdentityRole<Guid>, Guid>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // DbSets for all entities - kept for reference but may not be used with MongoDB
    public DbSet<Group> Groups => Set<Group>();
    public DbSet<GroupMember> GroupMembers => Set<GroupMember>();
    public DbSet<Session> Sessions => Set<Session>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductShare> ProductShares => Set<ProductShare>();
    public DbSet<Debt> Debts => Set<Debt>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // EF Core configurations commented out since we're migrating to MongoDB
        // These may be useful if you want to support both databases in the future
    }
}