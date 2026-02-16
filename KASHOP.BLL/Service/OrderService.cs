using System;
using KASHOP.DAL.DTO.Response;
using KASHOP.DAL.Models;
using KASHOP.DAL.Repository;
using Mapster;
using Microsoft.Identity.Client;

namespace KASHOP.BLL.Service;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;
    public OrderService(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }
    public async Task<List<OrderResponse>> GetOrderAsync(OrderStatusEnum status)
    {
        var orders =  await _orderRepository.GetOrdersByStatusAsync(status);
        return  orders.Adapt<List<OrderResponse>>();
 
    }

    public async Task<Order?> GetOrderByIdASync(int orderId)
    {
        return await _orderRepository.GetOrderByIdAsync(orderId);
    }

    public async Task<BaseResponse> UpdateOrderStatusAsync(int orderId, OrderStatusEnum newStatus)
    {
        var order = await _orderRepository.GetOrderByIdAsync(orderId);
        order.OrderStatus = newStatus;
       
       if(newStatus == OrderStatusEnum.Delivered)
        {
            order.paymentStatusEnum = PaymentStatusEnum.Paid;
        }
        // else if(newStatus == OrderStatusEnum.Cancelled)
        // {
        //     if(order.OrderStatus == OrderStatusEnum.Shipped)
        //     {
        //         return new BaseResponse
        //         {
        //             Success = false,
        //             Message = "Can't cancelled this order"
        //         };
        //     }
        // }

        await _orderRepository.UpdateAsync(order);
        return new BaseResponse
        {
            Success = true,
            Message = "Order Status updated"
        }; 
    }
}
