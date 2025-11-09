using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using System;
using Microsoft.AspNetCore.Http;

namespace SZM_2401338078.Pages
{
    public class LoginModel : PageModel
    {
        [BindProperty]
        public InputModel Input { get; set; } = new InputModel();
        
        public string ReturnUrl { get; set; } = string.Empty;
        
        [TempData]
        public string ErrorMessage { get; set; } = string.Empty;
        
        public class InputModel
        {
            [Required(ErrorMessage = "请输入工号")]
            [Display(Name = "工号")]
            public string WorkId { get; set; } = string.Empty;
            
            [Required(ErrorMessage = "请输入密码")]
            [DataType(DataType.Password)]
            [Display(Name = "密码")]
            public string Password { get; set; } = string.Empty;
            
            [Display(Name = "记住我")]
            public bool RememberMe { get; set; }
        }
        
            public void OnGet(string? returnUrl = null)
        {
            if (!string.IsNullOrEmpty(ErrorMessage))
            {
                ModelState.AddModelError(string.Empty, ErrorMessage);
            }
            
            // 确保返回URL是有效的本地URL
            ReturnUrl = string.IsNullOrEmpty(returnUrl) ? "/LoginSuccess" : returnUrl;
        }
        
        // 服务器端登录处理逻辑
        // 注意：前端JavaScript也实现了登录逻辑，但服务器端也需要实现以提供完整功能
        public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
        {
            // 确保返回URL是有效的本地URL
            ReturnUrl = string.IsNullOrEmpty(returnUrl) ? "/Index" : returnUrl;
            
            // 检查Input是否为null
            if (Input == null)
            {
                ModelState.AddModelError(string.Empty, "输入数据无效");
                return Page();
            }
            
            if (ModelState.IsValid)
            {
                try
                {
                    // 检查必要的输入字段是否为空
                    if (string.IsNullOrEmpty(Input.WorkId) || string.IsNullOrEmpty(Input.Password))
                    {
                        ModelState.AddModelError(string.Empty, "工号和密码不能为空");
                        return Page();
                    }
                    
                    // 确保HttpContext不为null
                    if (HttpContext == null)
                    {
                        ModelState.AddModelError(string.Empty, "登录过程中发生错误：上下文为空");
                        return Page();
                    }
                    
                    // 获取用户服务
                    var userService = HttpContext.RequestServices.GetRequiredService<SZM_2401338078.Services.IUserService>();
                    var jwtService = HttpContext.RequestServices.GetRequiredService<SZM_2401338078.Services.IJwtService>();
                    
                    // 确保服务不为null
                    if (userService == null || jwtService == null)
                    {
                        ModelState.AddModelError(string.Empty, "登录过程中发生错误：服务不可用");
                        return Page();
                    }
                    
                    // 验证用户凭据
                    var user = await userService.LoginAsync(Input.WorkId, Input.Password);
                    
                    if (user != null)
                    {
                        // 生成JWT令牌
                        var token = jwtService.GenerateToken(user);
                        
                        // 确保token不为null
                        if (string.IsNullOrEmpty(token))
                        {
                            ModelState.AddModelError(string.Empty, "登录过程中发生错误：无法生成令牌");
                            return Page();
                        }
                        
                        // 将令牌存储在Cookie中（如果选择了"记住我"）
                        if (Input.RememberMe)
                        {
                            // 设置长期Cookie
                            Response.Cookies.Append("auth_token", token, new CookieOptions
                            {
                                HttpOnly = true,
                                Secure = true,
                                SameSite = SameSiteMode.Strict,
                                Expires = DateTime.UtcNow.AddDays(7)
                            });
                        }
                        else
                        {
                            // 设置会话Cookie
                            Response.Cookies.Append("auth_token", token, new CookieOptions
                            {
                                HttpOnly = true,
                                Secure = true,
                                SameSite = SameSiteMode.Strict
                            });
                        }
                        
                        // 设置临时成功消息
                        TempData["SuccessMessage"] = "登录成功，欢迎回来！";
                        
                        // 重定向到返回URL
                        return LocalRedirect(ReturnUrl);
                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, "工号或密码错误");
                    }
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, "登录过程中发生错误：" + ex.Message);
                }
            }
            
            // 如果验证失败，重新显示表单
            return Page();
        }
    }
}