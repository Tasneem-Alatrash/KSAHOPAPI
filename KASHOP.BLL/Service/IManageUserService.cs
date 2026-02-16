using System;
using KASHOP.DAL.DTO.Request;
using KASHOP.DAL.DTO.Response;

namespace KASHOP.BLL.Service;

public interface IManageUserService
{
    Task<List<UserListResponse>> GetUsersAsync();
    Task<UserDetailsResponse> GetUserDetailsAsync();
    Task<BaseResponse> BlockedUserAsync(string userId);
    Task<BaseResponse> UnBlockedAsync(string userId);
    Task<BaseResponse> ChangeUserRoleAsync(ChangeUserRoleRequest request);
}
