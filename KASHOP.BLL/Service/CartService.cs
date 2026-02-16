using System;
using KASHOP.DAL.DTO.Request;
using KASHOP.DAL.DTO.Response;
using KASHOP.DAL.Models;
using KASHOP.DAL.Repository;
using Mapster;

namespace KASHOP.BLL.Service;

public class CartService : ICartService
{
    private readonly IProductRepository _productRepository;
    private readonly ICartRepository _cartRepository;
    public CartService(IProductRepository productRepository, ICartRepository cartRepository)
    {
        _productRepository = productRepository;
        _cartRepository = cartRepository;
    }

    public async Task<BaseResponse> AddToCartAsync(string userId, AddToCartRequest request)
    {
        var product = await _productRepository.FindByIdAsync(request.productId);
        if (product is null)
        {
            return new BaseResponse
            {
                Success = false,
                Message = "Product not found."
            };
        }
        if (product.Quantity < request.Count)
        {
            return new BaseResponse
            {
                Success = false,
                Message = "Not enough stock available."
            };
        }

        var cartItem = await _cartRepository.GetCartItemAsync(userId, request.productId);
        if (cartItem is not null)
        {
            cartItem.Count += request.Count;
            if(cartItem.Count > product.Quantity)
            {
                return new BaseResponse
                {
                    Success = false,
                    Message = "Not enough stock available."
                };
            }
            await _cartRepository.UpdateAsync(cartItem);
        }
        else
        {
            var cart = request.Adapt<Cart>();
            cart.UserId = userId;
            await _cartRepository.AddAsync(cart);
        }


        return new BaseResponse
        {
            Success = true,
            Message = "Product added to cart successfully."
        }; 
    }

    public async Task<CartSummaryResponse> GetUserCartAsync(string userId, string lang = "en")
    {
        var cartItems = await _cartRepository.GetUserCartAsync(userId);
        var response = cartItems.Adapt<CartResponse>();
        var items = cartItems.Select(c => new CartResponse
        {
            productId = c.productId,
            productName = c.product.Translation.FirstOrDefault(t => t.Language == lang).Name,
            Count = c.Count,
            Price = c.product.Price,

        }).ToList();

        return new CartSummaryResponse
        {
            Items = items
        };
    }

    public async Task<BaseResponse> RemoveFromCartAsync(string userId , int productId)
    {
        var cartItems = await _cartRepository.GetCartItemAsync(userId , productId);
        if(cartItems is null)
        {
            return new BaseResponse
            {
              Success=false,
              Message = "Product is Not Found"  
            };
        }
        await _cartRepository.DeleteAsync(cartItems);
        return new BaseResponse
        {
            Success=true,
            Message ="item removed from cart"
        };
    }

    public async Task<BaseResponse> UpdateQuantityAsync(string userId , int productId , int count)
    {
        var cartItem = await _cartRepository.GetCartItemAsync(userId,productId);
        var product = await _productRepository.FindByIdAsync(productId);

        if(count <= 0)
        {
            return new BaseResponse
            {
                Success = false,
                Message = "Invalid count"
            };
        }
         if(product.Quantity < count)
        {
            return new BaseResponse
            {
                Success = false,
                Message = "Not enough stack"
            };
        }
        cartItem.Count = count;
        await _cartRepository.UpdateAsync(cartItem);
        return new BaseResponse
        {
            Success = true,
            Message = "Quantity updated succesfully"
        };
    }
    public async Task<BaseResponse> ClearCartAsync(string userId)
    {
        await _cartRepository.ClearCartAsync(userId);
        return new BaseResponse
        {
            Success = true,
            Message = "Cart cleared successfully."  
        };
    }
}
