using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using SZM_2401338078.Middleware;
using SZM_2401338078.Models;
using SZM_2401338078.Services;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SZM_2401338078.Controllers;

// 管理员控制器 - 演示高级控制器功能
public class AdminController : Controller
{
    private readonly IUserService _userService;
    private readonly IMerchantService _merchantService;

    public AdminController(IUserService userService, IMerchantService merchantService)
    {
        _userService = userService;
        _merchantService = merchantService;
    }

    // 默认动作方法
    public IActionResult Index()
    {
        ViewBag.Title = "管理员控制台";
        ViewData["WelcomeMessage"] = "欢迎访问管理员系统";
        return View();
    }

    // 演示不同的HTTP方法和特性路由
    [HttpGet("/admin/users")]
    public async Task<IActionResult> ManageUsers()
    {
        var users = await _userService.GetAllUsersAsync();
        return View(users);
    }

    [HttpGet("/admin/merchants")]
    public async Task<IActionResult> ManageMerchants()
    {
        var merchants = await _merchantService.GetAllMerchantsAsync();
        return View(merchants);
    }

    // 演示HttpPut方法
    [HttpPut("/admin/user/active/{id:int}")]
    public async Task<JsonResult> UpdateUserStatus(int id, bool active)
    {
        try
        {
            var user = await _userService.GetUserByIdAsync(id);
            if (user == null)
            {
                return Json(new { success = false, message = "用户不存在" });
            }
            
            // 由于User模型没有IsActive属性，这里我们只返回成功状态
            // 在实际应用中，可能需要更新用户的其他状态字段
            return Json(new { success = true });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }

    // 演示HttpDelete方法
    [HttpDelete("/admin/merchant/{id:int}")]
    public async Task<JsonResult> DeleteMerchant(int id)
    {
        try
        {
            var success = await _merchantService.DeleteMerchantAsync(id);
            return Json(new { success = success });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }

    // 演示自定义动作选择器的使用（将在中间件中实现）
    [HttpGet("/admin/settings")]
    [AdminOnly] // 自定义动作选择器，需要在中间件中实现
    public IActionResult Settings()
    {
        return View();
    }

    // 演示动态参数和路由
    [HttpGet("/admin/search/{type}/{keyword}")]
    public async Task<IActionResult> Search(string type, string keyword)
    {
        ViewBag.SearchType = type;
        ViewBag.Keyword = keyword;

        if (type == "user")
        {
            var allUsers = await _userService.GetAllUsersAsync();
            // 示例：使用ViewData传递搜索结果
            ViewData["SearchResults"] = allUsers;
            return View();
        }
        else if (type == "merchant")
        {
            var allMerchants = await _merchantService.GetAllMerchantsAsync();
            ViewData["SearchResults"] = allMerchants;
            return View();
        }
        return View();
    }

    // 演示ContentResult返回内容
    [HttpGet("/admin/content")]
    public ContentResult GetContent()
    {
        return Content("<h1>管理员专用内容</h1>", "text/html");
    }

    // 演示PartialViewResult返回分部视图
    [HttpGet("/admin/dashboard")]
    public PartialViewResult Dashboard()
    {
        // 创建仪表盘数据模型
        var dashboardData = new {
            UserCount = 150,
            MerchantCount = 20,
            OrderCount = 500
        };
        return PartialView("DashboardWidget", dashboardData);
    }

    // 演示FileResult的不同用法
    [HttpGet("/admin/report")]
    public FileResult GenerateReport(string format = "pdf")
    {
        string reportContent = "管理员报表\n用户统计: 150\n商户统计: 20\n订单统计: 500";
        byte[] fileBytes = System.Text.Encoding.UTF8.GetBytes(reportContent);
        
        if (format == "pdf")
        {
            return File(fileBytes, "application/pdf", "admin_report.pdf");
        }
        else if (format == "csv")
        {
            return File(fileBytes, "text/csv", "admin_report.csv");
        }
        return File(fileBytes, "text/plain", "admin_report.txt");
    }

    // 演示动态视图选择
    [HttpGet("/admin/dynamic")]
    public IActionResult DynamicView(string viewType)
    {
        ViewBag.ViewType = viewType;
        
        switch (viewType)
        {
            case "list":
                return View("DynamicList");
            case "grid":
                return View("DynamicGrid");
            default:
                return View("DynamicDefault");
        }
    }
}