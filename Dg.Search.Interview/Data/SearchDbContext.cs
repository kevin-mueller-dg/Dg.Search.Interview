using Microsoft.EntityFrameworkCore;

namespace Dg.Search.Interview.Data;

public class SearchDbContext : DbContext
{
    public DbSet<Product> Products { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>().HasKey(x => x.Id);

        modelBuilder.Entity<Product>(x => x.OwnsOne(p => p.Brand));
        modelBuilder.Entity<Product>(entity =>
            entity.OwnsMany(
                p => p.Properties,
                p =>
                    p.OwnsOne(property => property.Value, value => value.HasIndex(v => v.Id))
                        .HasIndex(property => property.Id)
            )
        );

        modelBuilder.Entity<Product>(x => x.HasIndex(p => p.SearchableName));

        base.OnModelCreating(modelBuilder);
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=search.db");

        base.OnConfiguring(optionsBuilder);
    }
}
