using ShoppingCartApp.Models;

namespace ShoppingCartApp.Services
{
    public class ProductService : IProductService
    {
        private readonly List<Product> _products;

        public ProductService()
        {
            _products = new List<Product>
            {
                new Product { Id = 1, Name = "Laptop", Price = 999.99m, Description = "High performance laptop", ImageUrl = "/images/laptop.png" },
                new Product { Id = 2, Name = "Smartphone", Price = 499.99m, Description = "Latest smartphone", ImageUrl = "/images/smartphone.png" },
                new Product { Id = 3, Name = "Headphones", Price = 199.99m, Description = "Noise cancelling headphones", ImageUrl = "/images/headphones.png" },
                new Product { Id = 4, Name = "Smart Watch", Price = 249.99m, Description = "Fitness tracker and smart watch", ImageUrl = "/images/smart_watch.png" },
                new Product { Id = 5, Name = "Tablet", Price = 349.99m, Description = "10-inch tablet", ImageUrl = "/images/tablet.png" }
            };
        }

        public List<Product> GetProducts()
        {
            return _products;
        }

        public Product? GetProduct(int id)
        {
            return _products.FirstOrDefault(p => p.Id == id);
        }
    }
}
