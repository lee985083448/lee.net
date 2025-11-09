using Microsoft.AspNetCore.Mvc;
using SZM_2401338078.Models;
using SZM_2401338078.Services;
using System.Threading.Tasks;

namespace SZM_2401338078.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly JwtService _jwtService;

    public AuthController(IUserService userService, JwtService jwtService)
    {
        _userService = userService;
        _jwtService = jwtService;
    }

    // 登录方法 - 使用UserService进行用户验证
    [HttpPost("login")]
    public async Task<ActionResult<object>> Login([FromBody] LoginRequest request)
    {
        if (string.IsNullOrEmpty(request.Username) || string.IsNullOrEmpty(request.Password))
        {
            return BadRequest("用户名和密码不能为空");
        }
        
        try
        {
            // 调用UserService中的LoginAsync方法进行用户验证
            // 注意：由于User模型中存储的是WorkId而不是Username，我们使用Username作为WorkId进行查询
            var user = await _userService.LoginAsync(request.Username, request.Password);
            
            if (user == null)
            {
                return Unauthorized("用户名或密码错误");
            }
            
            // 生成JWT token
            var token = _jwtService.GenerateToken(user);
            return Ok(new { token, user });
        }
        catch (Exception ex)
        {
            return Unauthorized("登录失败: " + ex.Message);
        }
    }
}

// 登录请求模型
public class LoginRequest
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
