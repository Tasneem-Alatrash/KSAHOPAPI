using System;
using KASHOP.DAL.Models;

namespace KASHOP.DAL.DTO.Request;

public class UpdateOrderStatusRequest
{
    public OrderStatusEnum Status{get;set;}
}
