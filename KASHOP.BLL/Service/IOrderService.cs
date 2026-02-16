using System;
using KASHOP.DAL.DTO.Response;
using KASHOP.DAL.Models;

namespace KASHOP.BLL.Service;

public interface IOrderService
{
    Task<List<OrderResponse>> GetOrderAsync(OrderStatusEnum status);
    Task<BaseResponse> UpdateOrderStatusAsync(int orderId , OrderStatusEnum newStatus);
    Task<Order?> GetOrderByIdASync(int orderId);
    }
