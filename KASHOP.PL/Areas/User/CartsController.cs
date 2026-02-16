using System.Security.Claims;
using KASHOP.BLL.Service;
using KASHOP.DAL.DTO.Request;
using KASHOP.DAL.Repository;
using KASHOP.PL.Resources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace KASHOP.PL.Areas.User
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CartsController : ControllerBase
    {
        private readonly ICartService _cartService;
        private readonly IStringLocalizer<SharedResources> _localizer;
        public CartsController(ICartService cartService , IStringLocalizer<SharedResources> localizer )
        {
            _cartService = cartService;
            _localizer = localizer;
        }
        [HttpPost("")]
        public async Task<IActionResult> AddToCart([FromBody] AddToCartRequest request)
        {
           var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
           var response = await _cartService.AddToCartAsync(userId , request);
             
            return Ok(new { message = _localizer["Success"].Value  , response});
        }
        [HttpGet("")]
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var response = await _cartService.GetUserCartAsync(userId);
            return Ok(response); 
        }
        [HttpPatch("{productId}")]
        public async Task<IActionResult> UpdateQuantityAsync([FromRoute] int productId , [FromBody] UpdateQuantityRequest request)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var response = await _cartService.UpdateQuantityAsync(userId,productId,request.Count);
            if (!response.Success)
            {
                return BadRequest(response);
            }
            return Ok(response);
        }
       [HttpDelete("")]
        public async Task<IActionResult> ClearCart()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var response = await _cartService.ClearCartAsync(userId);
            return Ok(new { message = _localizer["Success"].Value, response });
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletItemFromCart([FromRoute] int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var response = await _cartService.RemoveFromCartAsync(userId ,id);
            return Ok(new { message = _localizer["Success"].Value, response });
        } 

        
    }
}
