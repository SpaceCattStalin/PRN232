using ElectricVManagement.GraphQLWebAPI.BaoTDQ.Permission;
using ElectricVManagement.Repositories.BaoTDQ.Models;
using ElectricVManagement.Services.BaoTDQ.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ElectricVManagement.GraphQLWebAPI.BaoTDQ.Controllers;

[Route("api/[controller]")]
[ApiController]
public class SystemUserAccountsController : ControllerBase
{
    private readonly IConfiguration _config;
    private readonly SystemUserAccountService _userAccountsService;

    public SystemUserAccountsController(IConfiguration config, SystemUserAccountService userAccountsService)
    {
        _config = config;
        _userAccountsService = userAccountsService;
    }

    [HttpPost("Login")]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        var user = _userAccountsService.GetUserAccount(request.UserName, request.Password);

        if (user == null || user.Result == null)
            return Unauthorized();

        var token = GenerateJSONWebToken(user.Result);

        return Ok(token);
    }

    //private string GenerateJSONWebToken(SystemUserAccount systemUserAccount)
    //{
    //    if (systemUserAccount.RoleId == 3)
    //    {
    //        return string.Empty;
    //    }

    //    var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
    //    var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

    //    var token = new JwtSecurityToken(_config["Jwt:Issuer"]
    //            , _config["Jwt:Audience"]
    //            , new Claim[]
    //            {
    //                //new(ClaimTypes.Name, systemUserAccount.UserName),
    //                new(ClaimTypes.Email, systemUserAccount.Email),
    //                new(ClaimTypes.Role, systemUserAccount.RoleId.ToString()),
    //            },
    //            expires: DateTime.Now.AddMinutes(120),
    //            signingCredentials: credentials
    //        );

    //    var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

    //    return tokenString;
    //}
    private string GenerateJSONWebToken(SystemUserAccount systemUserAccount)
    {
        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        // Build claims
        var claims = new List<Claim>
    {
        new Claim(ClaimTypes.Email, systemUserAccount.Email),
        new Claim(ClaimTypes.Name, systemUserAccount.UserName),
        new Claim(ClaimTypes.Role, systemUserAccount.RoleId.ToString())
    };

        // Add permissions based on RoleId
        if (systemUserAccount.RoleId == 1) // Admin
        {
            claims.Add(new Claim("Permission", Permissions.CustomerCreate));
            claims.Add(new Claim("Permission", Permissions.CustomerEdit));
            claims.Add(new Claim("Permission", Permissions.CustomerView));
            claims.Add(new Claim("Permission", Permissions.CustomerViewDetail));
            claims.Add(new Claim("Permission", Permissions.CustomerDelete));
            claims.Add(new Claim("Permission", Permissions.CustomerCanSearch));
        }
        else if (systemUserAccount.RoleId == 2) // Manager
        {
            claims.Add(new Claim("Permission", Permissions.CustomerView));
            claims.Add(new Claim("Permission", Permissions.CustomerViewDetail));
            claims.Add(new Claim("Permission", Permissions.CustomerCanSearch));
        }
        else if (systemUserAccount.RoleId == 3) // Employee
        {
            claims.Add(new Claim("Permission", Permissions.CustomerView));
            claims.Add(new Claim("Permission", Permissions.CustomerCanSearch));
        }

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.Now.AddMinutes(120),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }


    public sealed record LoginRequest(string UserName, string Password);
}