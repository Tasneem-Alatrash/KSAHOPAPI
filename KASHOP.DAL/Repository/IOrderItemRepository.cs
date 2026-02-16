using System;
using KASHOP.DAL.Models;

namespace KASHOP.DAL.Repository;

public interface IOrderItemRepository
{
    Task AddRangeAsync(List<OrderItem> orderItem);
}
