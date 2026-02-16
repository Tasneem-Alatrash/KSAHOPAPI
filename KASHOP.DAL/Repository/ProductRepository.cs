using System;
using KASHOP.DAL.DTO.Response;
using KASHOP.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace KASHOP.DAL.Repository;

public class ProductRepository : IProductRepository
{
    private readonly ApplicationDbContext _context;
    public ProductRepository(ApplicationDbContext context)
    {
      
        _context = context;
    }
      public async Task<List<Product>> GetAllAsync()
    {
        return await _context.Products.Include(p=>p.Translation).Include(u=>u.User).Include(c => c.subImages).ToListAsync();
    }
    public async Task<Product> AddAsync(Product request)
    {
        await _context.AddAsync(request);
        await _context.SaveChangesAsync();
        return request;
    }
    public async Task<Product> FindByIdAsync(int id)
    {
        return await _context.Products.Include(p => p.Translation)
        .Include(c => c.subImages)
        .Include(c => c.Reviews).ThenInclude(r => r.User)
        .FirstOrDefaultAsync(p => p.Id == id);
    }

    public IQueryable<Product> Query()
    {
        return _context.Products.Include(p=>p.Translation).AsQueryable();
    }
    public async Task<bool> DecreaseQuantitesAsync(List<(int productId, int quantity)> items )
    {
        var productIds = items.Select(i => i.productId).ToList(); 
        var products = await _context.Products.Where(p => productIds.Contains(p.Id)).ToListAsync();
        foreach(var product in products)
        {
            var item = items.FirstOrDefault(p => p.productId == product.Id);
             
             if (product.Quantity < item.quantity)
             {
                 return false; 
             }
             product.Quantity -= item.quantity;
        }
       
        await _context.SaveChangesAsync();
        return true;
    }
}
