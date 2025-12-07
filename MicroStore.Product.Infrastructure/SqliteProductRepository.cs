using Microsoft.EntityFrameworkCore;
using MicroStore.Product.Domain;
using ProductEntity = MicroStore.Product.Domain.Product;

namespace MicroStore.Product.Infrastructure;

public class SqliteProductRepository : IProductRepository
{
    private readonly ProductDbContext _db;

    public SqliteProductRepository(ProductDbContext db)
    {
        _db = db;
    }

    public async Task<IEnumerable<ProductEntity>> GetAllAsync()
    {
        return await _db.Products.AsNoTracking().ToListAsync();
    }
}
