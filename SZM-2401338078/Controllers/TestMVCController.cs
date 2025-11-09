using Microsoft.AspNetCore.Mvc;

namespace SZM_2401338078.Controllers;

// 专门用于测试MVC功能的控制器
public class TestMVCController : Controller
{
    // 直接返回内容，不使用视图
    [HttpGet("/testmvc/content")]
    public IActionResult ContentTest()
    {
        return Content("TestMVC控制器内容测试 - 直接返回ContentResult", "text/html");
    }
    
    // 返回简单视图
    [HttpGet("/testmvc/view")]
    public IActionResult ViewTest()
    {
        return View();
    }
}