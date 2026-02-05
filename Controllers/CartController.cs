using Microsoft.AspNetCore.Mvc;
using ShoppingCartApp.Services;

namespace ShoppingCartApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;

        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }

        [HttpGet]
        public IActionResult GetCart()
        {
            return Ok(_cartService.GetCartItems());
        }

        [HttpPost("add/{productId}")]
        public IActionResult AddToCart(int productId)
        {
            _cartService.AddToCart(productId);
            return Ok(new { count = _cartService.GetItemCount(), total = _cartService.GetTotal() });
        }

        [HttpPost("remove/{productId}")]
        public IActionResult RemoveFromCart(int productId)
        {
            _cartService.RemoveFromCart(productId);
            return Ok(new { count = _cartService.GetItemCount(), total = _cartService.GetTotal() });
        }
    }
}
