using System.Collections.Generic;
using System.Threading.Tasks;

namespace MicroStore.Product.Domain;

public interface IProductRepository
{
    Task<IEnumerable<Product>> GetAllAsync();
}
