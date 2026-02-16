using System;
using System.Security.Cryptography;
using KASHOP.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace KASHOP.DAL.Repository;

public class OrderRepository : IOrderRepository
{
     private readonly ApplicationDbContext _context;
    public OrderRepository(ApplicationDbContext context)
    {
        _context = context;
    }
  
    public async Task<Order> AddAsync(Order request)
    {
        await _context.Orders.AddAsync(request);
        await _context.SaveChangesAsync();
        return request;
    }
    public async Task<Order> GetBySessionIdAsync(string sessionId)
    {
        return await _context.Orders.FirstOrDefaultAsync(o=>o.SessionId == sessionId);
    }

    public async Task<Order?> GetOrderByIdAsync(int orderid)
    {
        return await _context.Orders.Include(o => o.User).Include(o => o.OrderItems).FirstOrDefaultAsync(o => o.Id == orderid);
    }

    public async Task<List<Order>> GetOrdersByStatusAsync(OrderStatusEnum Status)
    {
        return await _context.Orders.Where(o=>o.OrderStatus == Status).Include(o=>o.User).ToListAsync();
    }
    public async Task<bool> HasUserDeliverdForProduct(string userId , int productId)
    {
        return await _context.Orders.Where(o => o.UserId == userId && o.OrderStatus == OrderStatusEnum.Delivered)
        .SelectMany(o => o.OrderItems).AnyAsync(oi => oi.ProductId == productId);
      
    
    }

    public async Task<Order> UpdateAsync(Order order)
    {
        _context.Orders.Update(order);
        await _context.SaveChangesAsync();
        return order;
    }

   
}
