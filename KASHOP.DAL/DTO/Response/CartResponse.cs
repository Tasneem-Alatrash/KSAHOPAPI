using System;

namespace KASHOP.DAL.DTO.Response;

public class CartResponse
{
    public int productId {get; set;}
    public string productName {get; set;}
    public int Count{get; set;}
    public decimal Price{get; set;}
    public decimal TotalPrice => Price * Count;
}
