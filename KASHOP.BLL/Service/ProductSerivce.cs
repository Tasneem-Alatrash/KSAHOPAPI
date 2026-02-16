using System;
using KASHOP.DAL;
using KASHOP.DAL.DTO.Request;
using KASHOP.DAL.DTO.Response;
using KASHOP.DAL.Models;
using KASHOP.DAL.Repository;
using Mapster;

namespace KASHOP.BLL.Service;

public class ProductSerivce : IProductService
{
    private readonly IProductRepository _productRepository;
    private readonly IFileService _fileService;
    public ProductSerivce(IProductRepository productRepository, IFileService fileService)
    {
        _productRepository = productRepository;
        _fileService = fileService;
    }
    public async Task<List<ProductResponse>> getAllProductsForAdminAsync()
    {
        var products = await _productRepository.GetAllAsync();
        return products.Adapt<List<ProductResponse>>();
    }
    public async Task<ProductResponse> createProductAsync(ProductRequest request)
    {
        var product = request.Adapt<Product>();
        if (request.MainImage != null)
        {
            var imagePath = await _fileService.UploadAsync(request.MainImage);
            product.MainImage = imagePath;
        }
        if (request.subImages != null)
        {
            product.subImages = new List<ProductImage>();
            foreach (var image in request.subImages)
            {
                var subImagePath = await _fileService.UploadAsync(image);
                product.subImages.Add(new ProductImage { ImageName = subImagePath });
            }
        }

        await _productRepository.AddAsync(product);
      
        return product.Adapt<ProductResponse>();
    }
    public async Task<PagintedResponse<ProductUserResponse>> GetAllProductsForUserAsync(string lang = "en" , int page = 1 , 
    int limit =10 , string? search = null
    , int? CategoryId = null
    ,decimal? minPrice = null
    , decimal? maxPrice = null
    , string? sortBy = null, bool asc = true)
    {
        var query = _productRepository.Query();

        if(search is not null)
        {
            query = query.Where(p => p.Translation.Any(t=>t.Language ==lang && t.Name.Contains(search) || t.Description.Contains(search) ) );
        }
        if(CategoryId is not null)
        {
            query = query.Where(p => p.CategoryId == CategoryId);
        }
        if(minPrice is not null)
        {
            query = query.Where(p => p.Price >= minPrice);
        }
        if(maxPrice is not null)
        {
            query = query.Where(p => p.Price <= maxPrice);
        }
        if(sortBy is not null)
        {
            sortBy = sortBy.ToLower();
            if(sortBy == "price")
            {
                query = asc ? query.OrderBy(p => p.Price) : query.OrderByDescending(p => p.Price);
            }
            else if(sortBy == "name")
            {
                query = asc ? query.OrderBy(p => p.Translation.FirstOrDefault(t => t.Language == lang).Name) 
                : query.OrderByDescending(p => p.Translation.FirstOrDefault(t => t.Language == lang).Name);
            }
            else if(sortBy == "rate")
            {
                query = asc ? query.OrderBy(p => p.Rate) : query.OrderByDescending(p => p.Rate);
            }
            
        }

        int totalCount = query.Count();
         query = query.Skip((page-1) * limit).Take(limit);

        var response = query.BuildAdapter().AddParameters("lang" , lang).AdaptToType<List<ProductUserResponse>>();
        return new PagintedResponse<ProductUserResponse>()
        {
            
                TotalCount = totalCount,
                Page = page,
                Limit = limit,
                Data = response
            
        };
    }
    public async Task<ProductUserDetails> GetProductDetailsForUserAsync(int id, string lang = "en")
    {
        var product = await _productRepository.FindByIdAsync(id);
        var response = product.BuildAdapter().AddParameters("lang" , lang).AdaptToType<ProductUserDetails>();

        return response;
    }


}
