using Microsoft.AspNetCore.Mvc;

namespace SZM_2401338078.Controllers;

public class TestController : Controller
{
    // 最简单的控制器方法，返回不使用布局的视图
    [HttpGet("/test/basic")]
    public IActionResult Basic()
    {
        return View();
    }
    
    // 返回纯文本内容，不使用视图模板
    [HttpGet("/test/text")]
    public ContentResult TextResponse()
    {
        string message = "这是一个纯文本响应测试。\n\n" +
                        "当前时间: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\n" +
                        "如果您能看到此消息，说明ASP.NET Core能够正确处理HTTP请求并返回响应。";
        
        return Content(message, "text/plain; charset=utf-8");
    }
    
    // 超简单测试，不使用视图
    [HttpGet("/test/ultrabasic")]
    public IActionResult UltraBasic()
    {
        return Content("超简单测试页面 - 这是一个直接的ContentResult响应", "text/html");
    }
}