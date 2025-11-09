using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using SZM_2401338078.Models;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace SZM_2401338078.Services;

public class JwtService : IJwtService
{
    private readonly IConfiguration _configuration;

    public JwtService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public string GenerateToken(User user)
    {
        if (user == null)
        {
            throw new ArgumentNullException(nameof(user), "User cannot be null");
        }
        
        var claims = new[]
        {
            new Claim(ClaimTypes.Name, user.Name ?? string.Empty),
            new Claim(ClaimTypes.Role, user.Role ?? string.Empty),
            new Claim(ClaimTypes.UserData, user.WorkId ?? string.Empty)
        };

        // 使用默认密钥，避免配置为空时的错误
        var jwtKey = _configuration["Jwt:Key"] ?? "default-secret-key-for-development-only";
        var jwtIssuer = _configuration["Jwt:Issuer"] ?? "default-issuer";
        var jwtAudience = _configuration["Jwt:Audience"] ?? "default-audience";

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: jwtIssuer,
            audience: jwtAudience,
            claims: claims,
            expires: DateTime.Now.AddMinutes(30),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public bool ValidateToken(string token)
    {
        try
        {
            var jwtKey = _configuration["Jwt:Key"] ?? "default-secret-key-for-development-only";
            var jwtIssuer = _configuration["Jwt:Issuer"] ?? "default-issuer";
            var jwtAudience = _configuration["Jwt:Audience"] ?? "default-audience";

            var tokenHandler = new JwtSecurityTokenHandler();
            tokenHandler.ValidateToken(token, new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
                ValidateIssuer = true,
                ValidIssuer = jwtIssuer,
                ValidateAudience = true,
                ValidAudience = jwtAudience,
                ValidateLifetime = true
            }, out SecurityToken validatedToken);

            return true;
        }
        catch
        {
            return false;
        }
    }

    public ClaimsPrincipal? GetPrincipalFromToken(string token)
    {
        if (string.IsNullOrEmpty(token))
        {
            return null;
        }
        
        try
        {
            var jwtKey = _configuration["Jwt:Key"] ?? "default-secret-key-for-development-only";
            var jwtIssuer = _configuration["Jwt:Issuer"] ?? "default-issuer";
            var jwtAudience = _configuration["Jwt:Audience"] ?? "default-audience";

            var tokenHandler = new JwtSecurityTokenHandler();
            var principal = tokenHandler.ValidateToken(token, new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
                ValidateIssuer = true,
                ValidIssuer = jwtIssuer,
                ValidateAudience = true,
                ValidAudience = jwtAudience,
                ValidateLifetime = true
            }, out SecurityToken validatedToken);

            return principal;
        }
        catch
        {
            return null;
        }
    }
}
