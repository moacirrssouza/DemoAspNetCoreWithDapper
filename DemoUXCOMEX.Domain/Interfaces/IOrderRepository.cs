using DemoUXCOMEX.Domain.Entities;

namespace DemoUXCOMEX.Domain.Interfaces;

public interface IOrderRepository : IRepository<Order>
{
    Task<Order> GetOrderWithItemsAsync(int orderId);
}