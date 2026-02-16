using System;
using KASHOP.DAL.Models;

namespace KASHOP.DAL.Repository;

public interface IOrderRepository
{
    Task<Order> AddAsync(Order request);
    Task<Order> GetBySessionIdAsync(string sessionId);
    Task<Order> UpdateAsync(Order order);
    Task<List<Order>> GetOrdersByStatusAsync(OrderStatusEnum Status);
    Task<Order?> GetOrderByIdAsync(int orderid);
     Task<bool> HasUserDeliverdForProduct(string userId , int productId);
}
