using Microsoft.AspNetCore.Mvc.RazorPages;
using ShoppingCartApp.Models;
using ShoppingCartApp.Services;

namespace ShoppingCartApp.Pages
{
    public class IndexModel : PageModel
    {
        private readonly IProductService _productService;

        public IndexModel(IProductService productService)
        {
            _productService = productService;
        }

        public List<Product> Products { get; set; } = new List<Product>();

        public void OnGet()
        {
            Products = _productService.GetProducts();
        }
    }
}
