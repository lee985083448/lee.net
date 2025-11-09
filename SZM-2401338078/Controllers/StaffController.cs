using Microsoft.AspNetCore.Mvc;
using SZM_2401338078.Models;
using SZM_2401338078.Services;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;

namespace SZM_2401338078.Controllers;

// 教职工控制器 - 演示MVC控制器功能
public class StaffController : Controller
{
    private readonly IUserService _userService;

    public StaffController(IUserService userService)
    {
        _userService = userService;
    }

    // 常规路由: /Staff/Index
    // 演示ViewResult返回视图结果
    public async Task<IActionResult> Index()
    {
        // 使用ViewBag传递数据
        ViewBag.Title = "教职工管理系统";
        ViewBag.CurrentTime = System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

        // 使用ViewData传递数据
        ViewData["SystemName"] = "高校教职工餐饮信息管理系统";
        ViewData["UserType"] = "教职工";
        ViewData["WelcomeMessage"] = "欢迎使用教职工管理系统";

        // 从数据库获取实际用户数据
        var users = await _userService.GetAllUsersAsync();
        return View(users);
    }

    // 特性路由: /Staff/Details/{id}
    // 演示HttpGet动作选择器和参数传递
    [HttpGet("/Staff/Details/{id:int}")]
    public async Task<IActionResult> Details(int id)
    {
        try
        {
            // 从数据库获取指定ID的用户
            var user = await _userService.GetUserByIdAsync(id);
            return View(user);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    // 演示JsonResult返回JSON数据
    [HttpGet("/Staff/Api/GetAll")]
    public async Task<JsonResult> GetAllStaffApi()
    {
        // 从数据库获取所有用户
        var users = await _userService.GetAllUsersAsync();
        return Json(new { success = true, data = users });
    }

    // 演示RedirectResult重定向功能
    [HttpGet("/Staff/RedirectToIndex")]
    public RedirectResult RedirectToIndex()
    {
        return Redirect("/Staff/Index");
    }

    // 演示RedirectToActionResult重定向到动作方法
    [HttpGet("/Staff/GoToDetails")]
    public RedirectToActionResult GoToDetails(int id = 1)
    {
        return RedirectToAction("Details", new { id = id });
    }

    // 演示TempData的使用
    [HttpPost("/Staff/SetTempMessage")]
    public IActionResult SetTempMessage(string message)
    {
        TempData["SuccessMessage"] = message ?? "操作成功！";
        return RedirectToAction("Index");
    }

    // 演示FileResult返回文件
    [HttpGet("/Staff/DownloadTemplate")]
    public FileResult DownloadTemplate()
    {
        string content = "教职工信息导入模板\n工号,姓名,部门,职位,联系方式";
        byte[] fileBytes = System.Text.Encoding.UTF8.GetBytes(content);
        return File(fileBytes, "text/csv", "staff_template.csv");
    }
    
    // 演示PartialViewResult返回分部视图
    [HttpGet("/Staff/ProfileCard/{id:int}")]
    public async Task<PartialViewResult> ProfileCard(int id)
    {
        // 创建示例用户数据
        var user = new User {
            Id = id,
            WorkId = $"WORK{id:D6}",
            Name = $"教职工{id}",
            Email = $"staff{id}@example.com",
            Role = "Teacher"
        };
        
        return PartialView("_StaffProfilePartial", user);
    }
    
    // 演示ContentResult返回不同格式的内容
    [HttpGet("/Staff/Content/{format}")]
    public ContentResult GetContentByFormat(string format = "plain")
    {
        switch (format.ToLower())
        {
            case "html":
                return Content("<h2>教职工系统</h2><p>这是HTML格式的内容</p>", "text/html");
            case "json":
                return Content("{\"message\": \"这是JSON格式的内容\"}", "application/json");
            case "xml":
                return Content("<root><message>这是XML格式的内容</message></root>", "application/xml");
            default:
                return Content("这是纯文本格式的内容", "text/plain");
        }
    }
    
    // 演示BadRequestResult和参数验证
    [HttpPost("/Staff/Validate")]
    public IActionResult ValidateUser([FromBody] User user)
    {
        if (user == null)
        {
            return BadRequest("用户数据不能为空");
        }
        
        if (string.IsNullOrEmpty(user.Name))
        {
            ModelState.AddModelError("Name", "姓名不能为空");
        }
        
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        
        return Ok(new { success = true, message = "用户数据验证通过" });
    }
    
    // 演示RedirectToRouteResult
    [HttpGet("/Staff/GoToUser/{userId:int}")]
    public RedirectToRouteResult GoToUserDetails(int userId)
    {
        return RedirectToRoute(new {
            controller = "Staff",
            action = "Details",
            id = userId
        });
    }
    
    // 演示自定义ActionResult
    [HttpGet("/Staff/CustomResult")]
    public IActionResult CustomResult(string type = "success")
    {
        if (type == "error")
        {
            return StatusCode(500, "服务器内部错误");
        }
        else if (type == "notfound")
        {
            return NotFound("资源未找到");
        }
        
        return Ok(new {
            status = "success",
            message = "这是自定义的成功响应",
            timestamp = DateTime.Now
        });
    }
}