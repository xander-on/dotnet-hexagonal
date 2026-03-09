

using Infrastructure.Items;
using Infrastructure.Notes;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}

    // public DbSet<ItemModel> ItemsModel => Set<ItemModel>();
    public DbSet<ItemModel> ItemsModel { get; set; }
    public DbSet<NoteModel> NotesModel { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ItemModel>().ToTable("Items");
        modelBuilder.Entity<NoteModel>().ToTable("Notes")
            .HasOne(n => n.Item)
            .WithMany(i => i.Notes)
            .HasForeignKey(n => n.ItemId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}