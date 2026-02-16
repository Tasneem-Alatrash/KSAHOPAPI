using System;

namespace KASHOP.DAL.DTO.Request;

public class ChangeUserRoleRequest
{
    public string UserId { get; set; }
    public string Role { get; set; }
}
