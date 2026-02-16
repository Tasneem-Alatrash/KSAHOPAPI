using System.Runtime.CompilerServices;
using KASHOP.BLL.Service;
using KASHOP.DAL.DTO.Request;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace KASHOP.PL.Areas.Admin
{
    [Route("api/admin/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin" )]
    public class ManagesController : ControllerBase
    {
        private readonly IManageUserService _ManageUserService;
        public ManagesController(IManageUserService ManageUserService)
        {
            _ManageUserService = ManageUserService;
        }
        [HttpGet("")]
        public async Task<IActionResult> GetUsers()
        {
            var response = await _ManageUserService.GetUsersAsync();
            return Ok(response);
        }

        [HttpPatch("block/{id}")]
        public async Task<IActionResult> BlockUser([FromRoute] string id)
        => Ok(await _ManageUserService.BlockedUserAsync(id));

        [HttpPatch("Unblock/{id}")]
        public async Task<IActionResult> UnBlockUser([FromRoute] string id)
        => Ok(await _ManageUserService.UnBlockedAsync(id));
     
        [HttpPatch("change-role")]
        [Authorize(Roles ="SuperAdmin")]
        public async Task<IActionResult> ChangeRole([FromBody] ChangeUserRoleRequest request)
        => Ok(await _ManageUserService.ChangeUserRoleAsync(request));

    }
}
