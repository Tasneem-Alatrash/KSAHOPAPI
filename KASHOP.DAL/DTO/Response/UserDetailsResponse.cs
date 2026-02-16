using System;

namespace KASHOP.DAL.DTO.Response;

public class UserDetailsResponse
{
    public string Id { get; set; }
    public string FullName { get; set; }
    public string Email { get; set; }
    public string PhoneNumber { get; set; }
    public string City { get; set; }
    public string EmailConfirmed { get; set; } 
    public bool IsBlocked { get; set; }
    public List<string> Roles { get; set; }
}
