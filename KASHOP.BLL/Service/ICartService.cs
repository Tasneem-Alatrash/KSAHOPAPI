using System;
using KASHOP.DAL.DTO.Request;
using KASHOP.DAL.DTO.Response;
using KASHOP.DAL.Models;

namespace KASHOP.BLL.Service;

public interface ICartService 
{
    Task<BaseResponse> AddToCartAsync(string userId, AddToCartRequest request);
    Task<CartSummaryResponse> GetUserCartAsync(string userId, string lang = "en");
    Task<BaseResponse> ClearCartAsync(string userId);
    Task<BaseResponse> RemoveFromCartAsync(string userId , int productId);
    Task<BaseResponse> UpdateQuantityAsync(string userId , int productId , int count);
}
