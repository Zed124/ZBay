using DAL.Entities;

namespace DAL.Services.Interfaces
{
    public interface ICartService
    {
        Cart GetCustomerCart(int customerId);
        void AddToCart(int customerId, int productId);
        IEnumerable<CartItem> GetCartItems(int customerId);
        void IncreaseQuantity(int customerId, int productId);
        void DecreaseQuantity(int customerId, int productId);
        void RemoveItem(int customerId, int productId);
    }
}