using Microsoft.EntityFrameworkCore;
using MinimalAPI.Models;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

    public DbSet<Catergores> Catergores { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder
            .Entity<Catergores>()
            .HasData(
                new Catergores { Id = 1, Name = "Category 1" },
                new Catergores { Id = 2, Name = "Category 2" },
                new Catergores { Id = 3, Name = "Category 3" }
            );
    }
}
