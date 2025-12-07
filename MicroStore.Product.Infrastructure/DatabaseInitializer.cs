using System;
using Microsoft.EntityFrameworkCore;

namespace MicroStore.Product.Infrastructure;

public static class DatabaseInitializer
{
    public static void Initialize(ProductDbContext context)
    {
        // Ensure database directory exists before creating the database
        var connectionString = context.Database.GetConnectionString();
        if (!string.IsNullOrEmpty(connectionString))
        {
            // Extract directory from connection string (e.g., "Data Source=./data/products.db")
            var dataSourceMatch = System.Text.RegularExpressions.Regex.Match(connectionString, @"Data Source=([^;]+)");
            if (dataSourceMatch.Success)
            {
                var dbPath = dataSourceMatch.Groups[1].Value;
                var dbDirectory = Path.GetDirectoryName(dbPath);

                if (!string.IsNullOrEmpty(dbDirectory))
                {
                    try
                    {
                        Directory.CreateDirectory(dbDirectory);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Warning: Could not create database directory {dbDirectory}: {ex.Message}");
                    }
                }
            }
        }

        // Create database and apply seed data
        context.Database.EnsureCreated();
    }
}

