using Microsoft.EntityFrameworkCore;
using ProductEntity = MicroStore.Product.Domain.Product;

namespace MicroStore.Product.Infrastructure;

public class ProductDbContext : DbContext
{
    public ProductDbContext(DbContextOptions<ProductDbContext> options) : base(options)
    {
    }

    public DbSet<ProductEntity> Products => Set<ProductEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ProductEntity>().HasKey(p => p.Id);

        modelBuilder.Entity<ProductEntity>().HasData(
            new ProductEntity(1, "Laptop Pro 15", 1999.99, "Ultrabook 15\" CPU derniere generation 16 Go RAM", "https://placehold.co/600x400?text=Laptop+Pro"),
            new ProductEntity(2, "Souris Ergonomique", 79.90, "Souris sans fil haute precision prise en main naturelle", "https://placehold.co/600x400?text=Souris+Ergo"),
            new ProductEntity(3, "Clavier Mécanique", 129.50, "Clavier mécanique compact switches silencieux RGB", "https://placehold.co/600x400?text=Clavier+RGB"),
            new ProductEntity(4, "Casque ANC Studio", 249.00, "Casque sans fil ANC 30h d'autonomie", "https://placehold.co/600x400?text=Casque+ANC"),
            new ProductEntity(5, "Docking USB-C 12 ports", 189.00, "Station USB-C double HDMI Ethernet charge 100W", "https://placehold.co/600x400?text=Dock+USB-C")
        );
    }
}
