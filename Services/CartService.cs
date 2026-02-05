using ShoppingCartApp.Models;

namespace ShoppingCartApp.Services
{
    public class CartService : ICartService
    {
        private readonly List<CartItem> _cartItems = new List<CartItem>();
        private readonly IProductService _productService;

        public CartService(IProductService productService)
        {
            _productService = productService;
        }

        public void AddToCart(int productId)
        {
            var item = _cartItems.FirstOrDefault(c => c.ProductId == productId);
            if (item != null)
            {
                item.Quantity++;
            }
            else
            {
                var product = _productService.GetProduct(productId);
                if (product != null)
                {
                    _cartItems.Add(new CartItem
                    {
                        ProductId = productId,
                        Product = product,
                        Quantity = 1
                    });
                }
            }
        }

        public void RemoveFromCart(int productId)
        {
            var item = _cartItems.FirstOrDefault(c => c.ProductId == productId);
            if (item != null)
            {
                if (item.Quantity > 1)
                {
                    item.Quantity--;
                }
                else
                {
                    _cartItems.Remove(item);
                }
            }
        }

        public void ClearCart()
        {
            _cartItems.Clear();
        }

        public List<CartItem> GetCartItems()
        {
            return _cartItems;
        }

        public decimal GetTotal()
        {
            return _cartItems.Sum(i => (i.Product?.Price ?? 0) * i.Quantity);
        }

        public int GetItemCount()
        {
            return _cartItems.Sum(i => i.Quantity);
        }
    }
}
