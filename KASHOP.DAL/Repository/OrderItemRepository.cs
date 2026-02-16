using System;
using KASHOP.DAL.Models;

namespace KASHOP.DAL.Repository;

public class OrderItemRepository : IOrderItemRepository
{


     private readonly ApplicationDbContext _context;
    public OrderItemRepository(ApplicationDbContext context)
    {
        _context = context;
    }
    public async Task AddRangeAsync(List<OrderItem> orderItems)
    {
        await _context.OrderItems.AddRangeAsync(orderItems);
        await _context.SaveChangesAsync();
       
    }
}
