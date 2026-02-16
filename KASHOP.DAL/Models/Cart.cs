using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.Net.Http.Headers;

namespace KASHOP.DAL.Models;

[PrimaryKey(nameof(productId),nameof(UserId))]
public class Cart
{
    public int productId {get; set;}
    public Product product {get; set;}
    public string UserId{get; set;}
    public ApplicationUser User{get;set;}
    public int Count{get; set;}
}
