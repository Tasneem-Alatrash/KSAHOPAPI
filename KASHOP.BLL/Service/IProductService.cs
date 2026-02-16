using System;
using KASHOP.DAL.DTO.Request;
using KASHOP.DAL.DTO.Response;

namespace KASHOP.BLL.Service;

public interface IProductService
{

    Task<List<ProductResponse>> getAllProductsForAdminAsync( );
    Task<ProductResponse> createProductAsync(ProductRequest request);
     Task<PagintedResponse<ProductUserResponse>> GetAllProductsForUserAsync(string lang = "en" , int page = 1 , 
    int limit =10 , string? search = null
    , int? CategoryId = null
    ,decimal? minPrice = null
    , decimal? maxPrice = null
    , string? sortBy = null, bool asc = true);
    Task<ProductUserDetails> GetProductDetailsForUserAsync(int id, string lang = "en");
}
