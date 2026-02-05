using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ShoppingCartApp.Models;
using ShoppingCartApp.Services;

namespace ShoppingCartApp.Pages
{
    public class CartModel : PageModel
    {
        private readonly ICartService _cartService;

        public CartModel(ICartService cartService)
        {
            _cartService = cartService;
        }

        public List<CartItem> CartItems { get; set; } = new List<CartItem>();
        public decimal Total { get; set; }

        public void OnGet()
        {
            CartItems = _cartService.GetCartItems();
            Total = _cartService.GetTotal();
        }
        
        public IActionResult OnPostClear()
        {
            _cartService.ClearCart();
            return RedirectToPage();
        }
    }
}
