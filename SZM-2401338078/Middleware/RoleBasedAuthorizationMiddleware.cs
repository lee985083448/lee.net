using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text.Json;
using System.Threading.Tasks;

namespace RoleBasedAuthSystem.Middleware;

/// <summary>
/// 基于角色的授权中间件 - 处理不同角色用户的访问权限控制和动态菜单加载
/// </summary>
public class RoleBasedAuthorizationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RoleBasedAuthorizationMiddleware> _logger;

    public RoleBasedAuthorizationMiddleware(RequestDelegate next, ILogger<RoleBasedAuthorizationMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }
    
    /// <summary>
    /// 菜单项类
    /// </summary>
    public class MenuItem
    {
        public string Title { get; set; } = string.Empty;
        public string Path { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
        public List<MenuItem> Children { get; set; } = new List<MenuItem>();
        public bool IsVisible { get; set; } = true;
    }

    /// <summary>
    /// 处理HTTP请求，进行角色权限验证
    /// </summary>
    /// <param name="context">HTTP上下文</param>
    public async Task InvokeAsync(HttpContext context)
    {
        // 确保context不为null
        if (context == null)
        {
            _logger.LogError("HTTP上下文为空");
            return;
        }

        try
        {
            // 检查用户是否已认证
            if (context.User != null && context.User.Identity != null && context.User.Identity.IsAuthenticated)
            {
                var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
                var role = context.User.FindFirstValue(ClaimTypes.Role);
                
                _logger.LogInformation("已认证用户: {UserId}, 角色: {Role}", userId, role);

                // 确保role不为null
                if (string.IsNullOrEmpty(role))
                {
                    _logger.LogWarning("用户 {UserId} 没有分配角色", userId);
                    context.Response.StatusCode = StatusCodes.Status403Forbidden;
                    await context.Response.WriteAsync("访问被拒绝: 未分配角色");
                    return;
                }

                // 根据路径和角色进行权限检查
                var path = context.Request?.Path.Value?.ToLower();
                
                // 管理员可以访问所有路径
                if (role == "Admin")
                {
                    // 加载管理员菜单
                    LoadUserMenu(context, role);
                    await _next(context);
                    return;
                }
                
                // 如果路径为空，拒绝访问
                if (string.IsNullOrEmpty(path))
                {
                    _logger.LogWarning("用户 {UserId} 角色 {Role} 尝试访问空路径", userId, role);
                    context.Response.StatusCode = StatusCodes.Status403Forbidden;
                    await context.Response.WriteAsync("访问被拒绝: 无效路径");
                    return;
                }
                
                // 教师只能访问教师相关路径
                if (role == "Teacher" && 
                    (path.StartsWith("/api/teacher") || 
                     path.StartsWith("/api/common")))
                {
                    // 加载教师菜单
                    LoadUserMenu(context, role);
                    await _next(context);
                    return;
                }
                
                // 商户只能访问商户相关路径
                if (role == "Merchant" && 
                    (path.StartsWith("/api/merchant") || 
                     path.StartsWith("/api/common")))
                {
                    // 加载商户菜单
                    LoadUserMenu(context, role);
                    await _next(context);
                    return;
                }
                
                // 没有权限
                _logger.LogWarning("用户 {UserId} 角色 {Role} 尝试访问未授权路径: {Path}", 
                                  userId, role, path);
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                await context.Response.WriteAsync("访问被拒绝: 权限不足");
                return;
            }

            // 未认证用户可以访问的公开路径
            var requestPath = context.Request?.Path.Value?.ToLower() ?? string.Empty;
            
            // 检查URL参数中是否包含returnUrl，如果是从登录页面跳转过来的，应该允许访问
            var queryString = context.Request?.QueryString.Value?.ToLower() ?? string.Empty;
            bool isReturnFromLogin = queryString.Contains("returnurl") || queryString.Contains("returnurl");
            
            // 允许访问登录页面和登录成功页面（不区分大小写）
            if (requestPath.StartsWith("/login") || requestPath.Equals("/loginsuccess", StringComparison.OrdinalIgnoreCase))
            {
                await _next(context);
                return;
            }
            
            // 允许访问认证API
            if (requestPath.StartsWith("/api/auth"))
            {
                await _next(context);
                return;
            }
            
            // 允许访问数据演示API（无需认证）
            if (requestPath.StartsWith("/api/datademo"))
            {
                await _next(context);
                return;
            }
            
            // 允许访问Swagger相关路径
            if (requestPath.StartsWith("/swagger") ||
                requestPath.Equals("/swagger.json"))
            {
                await _next(context);
                return;
            }
            
            // 允许访问根路径，重定向到Swagger UI
            if (requestPath.Equals("/"))
            {
                context.Response.Redirect("/swagger/index.html");
                return;
            }

            // 允许访问favicon.ico
            if (requestPath.EndsWith("favicon.ico"))
            {
                await _next(context);
                return;
            }

            // 其他未认证请求返回401
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsync("访问被拒绝: 需要身份验证");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "处理请求时发生异常");
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await context.Response.WriteAsync("服务器内部错误");
        }
    }
    
    /// <summary>
    /// 根据用户角色加载动态菜单
    /// </summary>
    /// <param name="context">HTTP上下文</param>
    /// <param name="role">用户角色</param>
    private void LoadUserMenu(HttpContext context, string role)
    {
        try
        {
            var menuItems = GenerateMenuForRole(role);
            var menuJson = JsonSerializer.Serialize(menuItems);
            
            // 将菜单信息添加到HttpContext.Items中，方便后续处理
            context.Items["UserMenu"] = menuJson;
            context.Items["UserRole"] = role;
            
            _logger.LogInformation("已为角色 {Role} 加载动态菜单", role);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "加载用户菜单时发生异常");
        }
    }
    
    /// <summary>
    /// 根据角色生成菜单
    /// </summary>
    /// <param name="role">用户角色</param>
    /// <returns>菜单列表</returns>
    private List<MenuItem> GenerateMenuForRole(string role)
    {
        var menu = new List<MenuItem>();
        
        // 公共菜单项
        menu.Add(new MenuItem
        {
            Title = "首页",
            Path = "/dashboard",
            Icon = "home"
        });
        
        menu.Add(new MenuItem
        {
            Title = "个人中心",
            Path = "/profile",
            Icon = "user"
        });
        
        // 根据角色添加特定菜单项
        switch (role)
        {
            case "Admin":
                // 管理员菜单
                menu.Add(new MenuItem
                {
                    Title = "用户管理",
                    Path = "/admin/users",
                    Icon = "users",
                    Children = new List<MenuItem>
                    {
                        new MenuItem { Title = "用户列表", Path = "/admin/users/list" },
                        new MenuItem { Title = "添加用户", Path = "/admin/users/add" },
                        new MenuItem { Title = "角色管理", Path = "/admin/roles" }
                    }
                });
                
                menu.Add(new MenuItem
                {
                    Title = "商户管理",
                    Path = "/admin/merchants",
                    Icon = "store",
                    Children = new List<MenuItem>
                    {
                        new MenuItem { Title = "商户列表", Path = "/admin/merchants/list" },
                        new MenuItem { Title = "添加商户", Path = "/admin/merchants/add" },
                        new MenuItem { Title = "商户导出", Path = "/admin/merchants/export" }
                    }
                });
                
                menu.Add(new MenuItem
                {
                    Title = "订单管理",
                    Path = "/admin/orders",
                    Icon = "shopping-cart",
                    Children = new List<MenuItem>
                    {
                        new MenuItem { Title = "所有订单", Path = "/admin/orders/all" },
                        new MenuItem { Title = "订单统计", Path = "/admin/orders/stats" }
                    }
                });
                
                menu.Add(new MenuItem
                {
                    Title = "系统设置",
                    Path = "/admin/settings",
                    Icon = "cog"
                });
                break;
                
            case "Teacher":
                // 教师菜单
                menu.Add(new MenuItem
                {
                    Title = "课程管理",
                    Path = "/teacher/courses",
                    Icon = "book"
                });
                
                menu.Add(new MenuItem
                {
                    Title = "学生管理",
                    Path = "/teacher/students",
                    Icon = "user-graduate"
                });
                
                menu.Add(new MenuItem
                {
                    Title = "成绩管理",
                    Path = "/teacher/grades",
                    Icon = "chart-line"
                });
                break;
                
            case "Merchant":
                // 商户菜单
                menu.Add(new MenuItem
                {
                    Title = "我的订单",
                    Path = "/merchant/orders",
                    Icon = "shopping-cart",
                    Children = new List<MenuItem>
                    {
                        new MenuItem { Title = "待处理订单", Path = "/merchant/orders/pending" },
                        new MenuItem { Title = "已完成订单", Path = "/merchant/orders/completed" },
                        new MenuItem { Title = "订单统计", Path = "/merchant/orders/stats" }
                    }
                });
                
                menu.Add(new MenuItem
                {
                    Title = "商品管理",
                    Path = "/merchant/products",
                    Icon = "box"
                });
                
                menu.Add(new MenuItem
                {
                    Title = "商户设置",
                    Path = "/merchant/settings",
                    Icon = "store"
                });
                break;
        }
        
        return menu;
    }
}
