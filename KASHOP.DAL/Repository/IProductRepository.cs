using System;
using KASHOP.DAL.DTO.Response;
using KASHOP.DAL.Models;

namespace KASHOP.DAL.Repository;

public interface IProductRepository
{
        
    Task<List<Product>> GetAllAsync();

    Task<Product> AddAsync(Product request);
    Task<bool> DecreaseQuantitesAsync(List<(int productId, int quantity)> items );
    Task<Product> FindByIdAsync(int id);
    IQueryable<Product> Query();

}
