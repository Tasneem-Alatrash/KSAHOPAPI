using System;
using System.Security.Claims;
using KASHOP.DAL.Models;

namespace KASHOP.BLL.Service;

public interface ITokenService
{
    Task<string>  GenerateAccessToken(ApplicationUser user);
    string GenerateRefreshToken();
    ClaimsPrincipal GetPrincipalFromExpiredToken(string token);
}
