using System;
using KASHOP.DAL.DTO.Request;
using KASHOP.DAL.DTO.Response;
using KASHOP.DAL.Models;
using Mapster;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace KASHOP.BLL.Service;

public class ManageUserService : IManageUserService
{

    private readonly UserManager<ApplicationUser> _userManager;
    public ManageUserService(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }
    public async Task<List<UserListResponse>> GetUsersAsync()
    {
        var users = await _userManager.Users.ToListAsync();
        var response = users.Adapt<List<UserListResponse>>();
        for (int i = 0; i < users.Count; i++)
        {
            var roles = await _userManager.GetRolesAsync(users[i]);
            response[i].Roles = roles.ToList();
        }
        return response;
    }

    public Task<UserDetailsResponse> GetUserDetailsAsync()
    {
        throw new NotImplementedException();
    }

    public async Task<BaseResponse> BlockedUserAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        await _userManager.SetLockoutEnabledAsync(user, true);
        await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.MaxValue);

        await _userManager.UpdateAsync(user);
        return new BaseResponse
        {
            Success = true,
            Message = "user blocked "
        };
    }




    public async Task<BaseResponse> UnBlockedAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        await _userManager.SetLockoutEnabledAsync(user, false);
        await _userManager.SetLockoutEndDateAsync(user, null);

        await _userManager.UpdateAsync(user);
        return new BaseResponse
        {
            Success = true,
            Message = "user UnBlocked succesfully "
        };
    }
    public async Task<BaseResponse> ChangeUserRoleAsync(ChangeUserRoleRequest request)
    {
        var user = await _userManager.FindByIdAsync(request.UserId);
        var currentRoles = await _userManager.GetRolesAsync(user);
        await _userManager.RemoveFromRolesAsync(user, currentRoles);
        await _userManager.AddToRoleAsync(user, request.Role);
        return new BaseResponse
        {
            Success = true,
            Message = "Role Updated"
        };
    }
}
