

using Infrastructure.Models;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public class ItemsDbContext : DbContext
{
    public ItemsDbContext(DbContextOptions<ItemsDbContext> options) : base(options) {}

    // public DbSet<ItemModel> ItemsModel => Set<ItemModel>();
    public DbSet<ItemModel> ItemsModel { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ItemModel>().ToTable("Items");
    }
}