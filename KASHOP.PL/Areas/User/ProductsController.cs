using System.Security.Claims;
using KASHOP.BLL.Service;
using KASHOP.DAL.DTO.Request;
using KASHOP.PL.Resources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace KASHOP.PL.Areas.User
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IStringLocalizer<SharedResources> _localizer;
        private readonly IProductService _productService;   
        private readonly IReviewService _reviewService; 
        public ProductsController(IStringLocalizer<SharedResources> localizer , IProductService productService
         , IReviewService reviewService)
        {
            _localizer = localizer; 
            _productService = productService;
            _reviewService = reviewService;
        }

        [HttpGet("")]
        public async Task<IActionResult> Index([FromQuery] string lang="en" ,
        [FromQuery] int page =1 , [FromQuery] int limit =10 , 
        [FromQuery] string? search = null, [FromQuery] int? CategoryId = null, 
        [FromQuery] decimal? minPrice = null, [FromQuery] decimal? maxPrice = null
        , [FromQuery] string? sortBy = null, [FromQuery] bool asc = true)
        {
            var products = await _productService.GetAllProductsForUserAsync(lang, page, limit, search, CategoryId, minPrice, maxPrice, sortBy, asc);
            return Ok(new
            {
                Message = _localizer["Success"].Value,
                products
            });
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> Details([FromRoute] int id , [FromQuery] string lang="en")
        {
            var product = await _productService.GetProductDetailsForUserAsync(id,lang);
            return Ok(new
            {
                Message = _localizer["Success"].Value,
                product
            });
        }
        [HttpPost("{productId}/reviews")]
        [Authorize]
        public async Task<IActionResult> AddReview([FromRoute] int productId , [FromBody] CreateReviewRequest request)
        {
            var userid = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var response = await _reviewService.AddReviewAsync(userid , productId , request);
            if(!response.Success)
            {
                return BadRequest(new {message = response.Message });
            }
            return Ok(new {message = response.Message });

        }
    }
}
