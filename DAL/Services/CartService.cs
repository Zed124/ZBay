using DAL.Entities;
using DAL.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DAL.Services
{
    public class CartService : ICartService
    {
        private readonly AppDbContext _context;

        public CartService(AppDbContext context)
        {
            _context = context;
        }

        public Cart GetCustomerCart(int customerId)
        {
            var cart = _context.Carts
                .Include(c => c.CartItems)
                .ThenInclude(ci => ci.Product)
                .FirstOrDefault(c => c.CustomerID == customerId);

            if (cart == null)
            {
                cart = new Cart
                {
                    CustomerID = customerId
                };

                _context.Carts.Add(cart);
                _context.SaveChanges();
            }

            return cart;
        }

        public void AddToCart(int customerId, int productId)
        {
            var cart = GetCustomerCart(customerId);

            var item = cart.CartItems
                .FirstOrDefault(x => x.ProductID == productId);

            if (item == null)
            {
                item = new CartItem
                {
                    CartID = cart.ID,
                    ProductID = productId,
                    Quantity = 1
                };

                _context.CartItems.Add(item);
            }
            else
            {
                item.Quantity++;
            }

            _context.SaveChanges();
        }

        public IEnumerable<CartItem> GetCartItems(int customerId)
        {
            var cart = _context.Carts
                .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.Product)
                        .ThenInclude(p => p.ProductCategory)
                .FirstOrDefault(c => c.CustomerID == customerId);

            if (cart == null)
                return Enumerable.Empty<CartItem>();

            return cart.CartItems;
        }

        public void IncreaseQuantity(int customerId, int productId)
        {
            var cart = GetCustomerCart(customerId);

            var item = _context.CartItems
                .FirstOrDefault(x => x.CartID == cart.ID && x.ProductID == productId);

            if (item != null)
            {
                item.Quantity++;
                _context.SaveChanges();
            }
        }
        public void DecreaseQuantity(int customerId, int productId)
        {
            var cart = GetCustomerCart(customerId);

            var item = _context.CartItems
                .FirstOrDefault(x => x.CartID == cart.ID && x.ProductID == productId);

            if (item == null)
                return;

            item.Quantity--;

            if (item.Quantity <= 0)
            {
                _context.CartItems.Remove(item);
            }

            _context.SaveChanges();
        }
        public void RemoveItem(int customerId, int productId)
        {
            var cart = GetCustomerCart(customerId);

            var item = _context.CartItems
                .FirstOrDefault(x => x.CartID == cart.ID && x.ProductID == productId);

            if (item != null)
            {
                _context.CartItems.Remove(item);
                _context.SaveChanges();
            }
        }
    }
}