using ShoppingCartApp.Models;

namespace ShoppingCartApp.Services
{
    public interface ICartService
    {
        void AddToCart(int productId);
        void RemoveFromCart(int productId);
        void ClearCart();
        List<CartItem> GetCartItems();
        decimal GetTotal();
        int GetItemCount();
    }
}
