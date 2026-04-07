using Microsoft.EntityFrameworkCore;

namespace WPFEFC;

public class ProductionContext : DbContext
{
    // Map product and category to database
    public DbSet<Product> Products { get; set; }
    public DbSet<Category> Categories { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=products.db");
        optionsBuilder.UseLazyLoadingProxies();
    }
}