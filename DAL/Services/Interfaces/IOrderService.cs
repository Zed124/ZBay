using DAL.Entities;

namespace DAL.Services.Interfaces;

public interface IOrderService
{
    int Checkout(int customerId);
    IEnumerable<Order> GetOrders(int customerId);
}