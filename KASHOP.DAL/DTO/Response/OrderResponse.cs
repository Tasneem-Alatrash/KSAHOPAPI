using System;
using System.Text.Json.Serialization;
using KASHOP.DAL.Models;

namespace KASHOP.DAL.DTO.Response;

public class OrderResponse
{
    public int Id{get;set;}
    public OrderStatusEnum OrderStatus{get;set;}
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public  PaymentStatusEnum  paymentStatusEnum {get; set;}
    public decimal AmountPaid{get;set;}
    public string userName {get;set;} 
}
