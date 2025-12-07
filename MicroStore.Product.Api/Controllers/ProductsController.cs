using Microsoft.AspNetCore.Mvc;
using MicroStore.Product.Domain;
using ProductEntity = MicroStore.Product.Domain.Product;

namespace MicroStore.Product.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductRepository _repository;

    public ProductsController(IProductRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductEntity>>> GetAll()
    {
        Console.WriteLine("[ProductService] Fetching all products");
        var products = await _repository.GetAllAsync();
        return Ok(products);
    }
}
