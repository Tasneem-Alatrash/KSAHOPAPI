using System;

namespace KASHOP.DAL.Models;

public enum  OrderStatusEnum
{
    Pending = 1,
    Cancelled = 2,
    Approved = 3,

    Shipped = 4,
    Delivered = 5

}
public enum PaymentMethodEnum
{
    Cash = 1,
    Visa = 2,    
}
public enum PaymentStatusEnum
{
    UnPaid = 1,
    Paid =2

}
public class Order
{
    public int Id { get; set; }
    public OrderStatusEnum OrderStatus { get; set; } = OrderStatusEnum.Pending; 
    public DateTime OrderDate { get; set; } = DateTime.UtcNow;
    public DateTime? ShippingDate { get; set; }
    public PaymentMethodEnum PaymentMethod { get; set; } = PaymentMethodEnum.Cash;
    public string? SessionId{get;set;}
    public string? PaymentId{get;set;}
    public PaymentStatusEnum? paymentStatusEnum{get;set;} 
    public decimal? AmountPaid{get; set; }
    public string UserId{get;set;}
    public ApplicationUser User { get; set; }
    public List<OrderItem> OrderItems { get; set; }
}
