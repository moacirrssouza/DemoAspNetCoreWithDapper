using DemoUXCOMEX.Domain.Entities;
using DemoUXCOMEX.Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using Dapper;

namespace DemoUXCOMEX.Infrastructure.Repositories
{
    public class OrderRepository : BaseRepository, IOrderRepository
    {
        public OrderRepository(IConfiguration config) : base(config) { }

        public async Task<IEnumerable<Order>> GetAllAsync()
        {
            using var conn = Connection();

            var sql = @"
                SELECT o.Id AS Id,
                       o.Customer_Id,
                       o.OrderDate,
                       o.Status,
                       o.Total,
                       c.Id AS CustomerId,
                       c.Name,
                       c.Email
                FROM Orders o
                INNER JOIN Customers c ON o.Customer_Id = c.Id
                ORDER BY o.Id DESC";

            var orders = await conn.QueryAsync<Order, Customer, Order>(sql, (order, customer) =>
            {
                order.Customer = customer;
                return order;
            }, splitOn: "CustomerId");

            return orders;
        }

        public async Task<Order?> GetByIdAsync(int id)
        {
            using var conn = Connection();

            var sql = @"
                SELECT o.Id, o.OrderDate, o.Status, o.Total,
                       c.Id AS CustomerId, c.Name, c.Email, c.Phone
                FROM Orders o
                INNER JOIN Customers c ON o.Customer_Id = c.Id
                WHERE o.Id = @Id;";

            var result = await conn.QueryAsync<Order, Customer, Order>(sql, (order, customer) =>
            {
                order.Customer = customer;
                return order;
            }, new { Id = id }, splitOn: "CustomerId");

            return result.FirstOrDefault();
        }

        public async Task<int> AddAsync(Order order)
        {
            using var conn = Connection();
            conn.Open();
            using var transaction = conn.BeginTransaction();

            try
            {
                var orderSql = @"
                    INSERT INTO Orders (Customer_Id, OrderDate, Total, Status)
                    VALUES (@Customer_Id, @OrderDate, @Total, @Status);
                    SELECT CAST(SCOPE_IDENTITY() AS int);";

                int orderId = await conn.QuerySingleAsync<int>(orderSql, order, transaction);

                var itemSql = @"
                    INSERT INTO OrderItem (OrderId, ProductId, Quantity, UnitPrice)
                    VALUES (@OrderId, @ProductId, @Quantity, @UnitPrice);";

                foreach (var item in order.OrderItems)
                {
                    item.OrderId = orderId;
                    await conn.ExecuteAsync(itemSql, item, transaction);
                }

                transaction.Commit();
                return orderId;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public async Task UpdateAsync(Order order)
        {
            using var conn = Connection();
            await conn.ExecuteAsync(
                "UPDATE Orders SET Status=@Status, Total=@Total WHERE Id=@Id",
                order
            );
        }


        public async Task DeleteAsync(int id)
        {
            using var conn = Connection();
            conn.Open();
            using var transaction = conn.BeginTransaction();
            try
            {
                await conn.ExecuteAsync("DELETE FROM OrderItem WHERE OrderId = @Id", new { Id = id }, transaction);
                await conn.ExecuteAsync("DELETE FROM Orders WHERE Id = @Id", new { Id = id }, transaction);
                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public async Task<Order> GetOrderWithItemsAsync(int orderId)
        {
            using var conn = Connection();
            var sql = @"SELECT 
                                o.Id AS OrderId, o.Customer_Id, o.OrderDate, o.Status, o.Total,
                                c.Id AS CustomerId, c.Name, c.Email,
                                i.Id AS ItemId, i.ProductId, i.Quantity, i.UnitPrice, i.OrderId,
                                p.Id AS ProductId, p.Name AS ProductName, p.Price
                            FROM Orders o
                            INNER JOIN Customers c ON o.Customer_Id = c.Id
                            LEFT JOIN OrderItem i ON o.Id = i.OrderId
                            LEFT JOIN Products p ON i.ProductId = p.Id
                            WHERE o.Id = @OrderId";

            var orderDict = new Dictionary<int, Order>();

            var result = await conn.QueryAsync<Order, Customer, OrderItem, Product, Order>(
                sql,
                (order, customer, item, product) =>
                {
                    if (!orderDict.TryGetValue(order.Id, out var currentOrder))
                    {
                        currentOrder = order;
                        currentOrder.Customer = customer;
                        currentOrder.OrderItems = new List<OrderItem>();
                        orderDict.Add(currentOrder.Id, currentOrder);
                    }

                    if (item != null && product != null)
                    {
                        item.Product = product;
                        if (!currentOrder.OrderItems.Any(x => x.Id == item.Id))
                        {
                            currentOrder.OrderItems.Add(item);
                        }
                    }

                    return currentOrder;
                },
                new { OrderId = orderId },
                splitOn: "CustomerId,ItemId,ProductId"
            );

            return result.FirstOrDefault();
        }
    }
}