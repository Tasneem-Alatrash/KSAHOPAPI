using System;
using KASHOP.DAL.Models;

namespace KASHOP.DAL.Repository;

public interface ICartRepository
{
    Task AddAsync(Cart cart);
    Task<List<Cart>> GetUserCartAsync(string userId);
    Task<Cart?> GetCartItemAsync(string userId, int productId) ;
    Task<Cart> UpdateAsync(Cart cart);
    Task ClearCartAsync(string userId);
    Task DeleteAsync(Cart cartItem);
}
