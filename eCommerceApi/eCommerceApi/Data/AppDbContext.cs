using eCommerceApi.Models;
using Microsoft.EntityFrameworkCore;

namespace eCommerceApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Item> Items => Set<Item>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<LoginAttempt> LoginAttempts => Set<LoginAttempt>();
    public DbSet<BlockedIP> BlockedIPs => Set<BlockedIP>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {

        modelBuilder.Entity<BlockedIP>().HasKey(b => b.BlockID);
        modelBuilder.Entity<LoginAttempt>().HasKey(l => l.AttemptID);

        // Decimal precision
        modelBuilder.Entity<Item>().Property(i => i.UnitPrice).HasPrecision(10, 2);
        modelBuilder.Entity<Order>().Property(o => o.OrderTotalAmount).HasPrecision(10, 2);
        modelBuilder.Entity<Order>().Property(o => o.GSTAmount).HasPrecision(10, 2);
        modelBuilder.Entity<Order>().Property(o => o.PayableAmount).HasPrecision(10, 2);
        modelBuilder.Entity<OrderItem>().Property(oi => oi.UnitPrice).HasPrecision(10, 2);
        modelBuilder.Entity<OrderItem>().Property(oi => oi.TotalPrice).HasPrecision(10, 2);

        // Unique indexes
        modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();
        modelBuilder.Entity<User>().HasIndex(u => u.MobileNumber).IsUnique();
        modelBuilder.Entity<Order>().HasIndex(o => o.OrderRefNumber).IsUnique();
    }
}