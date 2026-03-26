using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using JsonSerializer = System.Text.Json.JsonSerializer;

namespace Dg.Search.Interview.Data;

public class SearchDbContext : DbContext
{
    public DbSet<Product> Products { get; set; }
    public DbSet<Brand> Brands { get; set; }
    public DbSet<Property> Properties { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>().HasKey(x => x.Id);
        modelBuilder.Entity<Product>().HasOne(x => x.Brand).WithMany(x => x.Products);
        modelBuilder.Entity<Product>().HasMany(x => x.Properties).WithMany(x => x.Products);
        modelBuilder.Entity<Brand>().HasKey(x => x.Id);
        modelBuilder.Entity<Property>().HasKey(x => x.Id);
        modelBuilder.Entity<Property>().OwnsOne(x => x.PropertyValue);

        base.OnModelCreating(modelBuilder);
    }

    public void AddData()
    {
        var file = File.ReadAllText("./Data/products.json");
        var data = JsonSerializer.Deserialize<Product[]>(file, JsonSerializerOptions.Web);
        
        Products.AddRange(data!);
        SaveChanges();
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=search.db");

        base.OnConfiguring(optionsBuilder);
    }
}
