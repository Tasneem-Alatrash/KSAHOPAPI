using System;

namespace KASHOP.DAL.DTO.Request;

public class AddToCartRequest
{
    public int productId {get; set;}
    public int Count{get; set;} = 1;
}
