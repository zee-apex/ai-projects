using ShoppingCartApp.Models;

namespace ShoppingCartApp.Services
{
    public interface IProductService
    {
        List<Product> GetProducts();
        Product? GetProduct(int id);
    }
}
