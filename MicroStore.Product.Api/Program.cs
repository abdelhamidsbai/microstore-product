using Microsoft.EntityFrameworkCore;
using MicroStore.Product.Domain;
using MicroStore.Product.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// DbContext + repository DI
builder.Services.AddDbContext<ProductDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("ProductsDb")));

builder.Services.AddScoped<IProductRepository, SqliteProductRepository>();

// Controllers + Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Initialize database via Infrastructure layer
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ProductDbContext>();
    DatabaseInitializer.Initialize(db);
}

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();
