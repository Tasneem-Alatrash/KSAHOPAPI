using System;

namespace KASHOP.DAL.DTO.Response;

public class UserListResponse
{
    public string Id{get; set;}
    public string FullName{ get; set; }
    public string Email{ get; set;}
    public bool LockoutEnabled{get; set;}
    public List<string> Roles {get; set;}


}
