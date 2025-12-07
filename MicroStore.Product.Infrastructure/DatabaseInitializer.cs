using Microsoft.EntityFrameworkCore;

namespace MicroStore.Product.Infrastructure;

public static class DatabaseInitializer
{
    public static void Initialize(ProductDbContext context)
    {
        // Ensure /app/data directory exists
        var dbDirectory = "/app/data";
        if (!Directory.Exists(dbDirectory))
        {
            Directory.CreateDirectory(dbDirectory);
        }

        // Create database and apply seed data
        context.Database.EnsureCreated();
    }
}
