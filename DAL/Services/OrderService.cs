using DAL;
using DAL.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using DAL.Entities;
public class OrderService : IOrderService
{
    private readonly AppDbContext _context;

    public OrderService(AppDbContext context)
    {
        _context = context;
    }

    public int Checkout(int customerId)
    {
        var cart = _context.Carts
            .Include(c => c.CartItems)
            .ThenInclude(ci => ci.Product)
            .FirstOrDefault(c => c.CustomerID == customerId);

        if (cart == null || !cart.CartItems.Any())
        {
            throw new Exception("Cart is empty.");
        }

        var order = new Order
        {
            CustomerID = customerId,
            OrderDate = DateTime.Now,
            TotalAmount = 0
        };

        _context.Orders.Add(order);

        _context.SaveChanges();

        decimal total = 0;

        foreach (var item in cart.CartItems)
        {
            if (item.Quantity > item.Product.Quantity)
            {
                throw new Exception($"{item.Product.ProductName} does not have enough stock.");
            }

            var orderItem = new OrderItem
            {
                OrderID = order.ID,
                ProductID = item.ProductID,
                Quantity = item.Quantity,
                UnitPrice = item.Product.Price
            };

            _context.OrderItems.Add(orderItem);
            item.Product.Quantity -= item.Quantity;
            total += item.Quantity * item.Product.Price;
        }

        order.TotalAmount = total;

        _context.CartItems.RemoveRange(cart.CartItems);

        _context.SaveChanges();

        return order.ID;
    }

    public IEnumerable<Order> GetOrders(int customerId)
    {
        return _context.Orders
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.Product)
            .Where(o => o.CustomerID == customerId)
            .OrderByDescending(o => o.OrderDate)
            .ToList();
    }
}