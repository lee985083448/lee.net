using Microsoft.AspNetCore.Mvc;using Microsoft.AspNetCore.Mvc.Filters;using System;

namespace SZM_2401338078.Middleware;

/// <summary>
/// 自定义动作选择器 - 只允许管理员访问
/// 演示动作选择器的自定义实现
/// </summary>
public class AdminOnlyAttribute : Attribute, IAuthorizationFilter
{
    public void OnAuthorization(AuthorizationFilterContext context)
    {
        // 检查用户是否已认证
        if (!context.HttpContext.User.Identity.IsAuthenticated)
        {
            // 如果未认证，重定向到登录页面
            context.Result = new RedirectToActionResult("Login", "Auth", null);
            return;
        }

        // 检查用户是否是管理员角色
        var role = context.HttpContext.User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;
        if (role != "Admin")
        {
            // 如果不是管理员，返回403禁止访问
            context.Result = new ForbidResult();
        }
    }
}