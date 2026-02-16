using System;
using KASHOP.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace KASHOP.DAL.Repository;

public class CartRepository : ICartRepository
{
    private readonly ApplicationDbContext _context;
    public CartRepository(ApplicationDbContext context)
    {
        _context = context;
    }
    public async Task AddAsync(Cart cart)
    {
        await _context.Carts.AddAsync(cart);
        await _context.SaveChangesAsync();
    }

    public async Task<List<Cart>> GetUserCartAsync(string userId)
    {
        return await _context.Carts.Where(c => c.UserId == userId).Include(c=>c.product.Translation)
        .ToListAsync();
    }
    public async Task<Cart?> GetCartItemAsync(string userId, int productId)
    {
       return await _context.Carts.Include(p => p.product).FirstOrDefaultAsync(c => c.UserId == userId && c.productId == productId);
    }

    public async Task<Cart> UpdateAsync(Cart cart)
    {
        _context.Carts.Update(cart);
        await _context.SaveChangesAsync();
        return cart;
    }
    public async Task ClearCartAsync(string userId)
    {
       var items = await _context.Carts.Where(c => c.UserId == userId).ToListAsync();
       _context.Carts.RemoveRange(items);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Cart cartItem)
    {
        _context.Carts.Remove(cartItem);
        await _context.SaveChangesAsync();
    }
}
