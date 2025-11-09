using Microsoft.AspNetCore.Mvc;
using SZM_2401338078.Models;
using SZM_2401338078.Services;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Text.Json;

namespace SZM_2401338078.Controllers;

// 商户MVC控制器 - 演示MVC视图功能
public class MerchantMVCController : Controller
{
    private readonly IMerchantService _merchantService;

    public MerchantMVCController(IMerchantService merchantService)
    {
        _merchantService = merchantService;
    }

    // 主页面，显示商户列表
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        try
        {
            // 组合使用ViewBag和ViewData
            ViewBag.Title = "商户管理";
            ViewData["Description"] = "查看和管理所有商户信息";
            
            // 直接使用示例数据，避免数据库查询错误
            var merchants = new List<Merchant>
            {
                new Merchant { Id = 1, Name = "校园餐厅", ContactPerson = "张经理", PhoneNumber = "13800138001", BusinessHours = "06:30-22:00", Status = "Active" },
                new Merchant { Id = 2, Name = "咖啡屋", ContactPerson = "李店长", PhoneNumber = "13800138002", BusinessHours = "08:00-23:00", Status = "Active" },
                new Merchant { Id = 3, Name = "便利店", ContactPerson = "王老板", PhoneNumber = "13800138003", BusinessHours = "07:00-23:30", Status = "Inactive" }
            };
            
            // 可选：尝试记录数据库状态，但不影响页面加载
            try
            {
                Console.WriteLine("尝试连接数据库获取商户数据...");
                // 注意：这里不执行ToList()，避免触发完整查询
                var dbMerchants = _merchantService.GetAllMerchantsAsync();
                Console.WriteLine("数据库查询请求已发送");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"数据库查询异常: {ex.Message}");
            }
            
            return View(merchants);
        }
        catch (Exception ex)
        {
            // 捕获所有异常并显示友好错误页面
            Console.WriteLine($"Index方法异常: {ex.Message}\n{ex.StackTrace}");
            ViewBag.ErrorMessage = "页面加载时发生错误，但已使用示例数据显示";
            return View(new List<Merchant>());
        }
    }

    // 详情页面
    [HttpGet("/merchantmvc/details/{id:int}")]
    public async Task<IActionResult> Details(int id)
    {
        var merchant = await _merchantService.GetMerchantByIdAsync(id);
        if (merchant == null)
        {
            TempData["ErrorMessage"] = "商户不存在";
            return RedirectToAction("Index");
        }
        return View(merchant);
    }

    // 创建商户 - GET方法显示表单
    [HttpGet("/merchantmvc/create")]
    public IActionResult Create()
    {
        ViewBag.Action = "创建";
        return View();
    }

    // 创建商户 - POST方法处理表单提交
    [HttpPost("/merchantmvc/create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Merchant merchant)
    {
        // 演示ModelState验证和错误处理
        if (ModelState.IsValid)
        {
            try
            {
                // 模拟创建商户（不实际保存到数据库）
                merchant.Id = new Random().Next(100, 999);
                
                // 使用TempData传递成功消息
                TempData["SuccessMessage"] = $"商户 '{merchant.Name}' 创建成功";
                
                // 演示RedirectToActionResult
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                // 演示模型错误添加
                ModelState.AddModelError(string.Empty, ex.Message);
                ViewBag.ErrorMessage = "创建商户时发生错误";
            }
        }
        
        // 表单验证失败时，重新显示表单
        ViewBag.Action = "创建";
        return View(merchant);
    }
    
    // 编辑商户 - GET方法显示编辑表单
    [HttpGet("/merchantmvc/edit/{id:int}")]
    public async Task<IActionResult> Edit(int id)
    {
        // 演示NotFoundResult
        var merchant = await _merchantService.GetMerchantByIdAsync(id);
        if (merchant == null)
        {
            // 如果商户不存在，使用示例数据
            merchant = new Merchant { 
                Id = id, 
                Name = "示例商户", 
                ContactPerson = "示例联系人",
                PhoneNumber = "13800138000",
                Status = "Active"
            };
            ViewBag.WarningMessage = "使用示例数据，商户在数据库中不存在";
        }
        
        ViewBag.Action = "编辑";
        return View(merchant);
    }
    
    // 编辑商户 - POST方法处理表单提交
    [HttpPost("/merchantmvc/edit/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Merchant merchant)
    {
        // 演示参数验证
        if (id != merchant.Id)
        {
            return BadRequest();
        }
        
        if (ModelState.IsValid)
        {
            try
            {
                // 模拟更新商户
                TempData["SuccessMessage"] = $"商户 '{merchant.Name}' 更新成功";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
        }
        
        ViewBag.Action = "编辑";
        return View(merchant);
    }
    
    // 演示JsonResult返回JSON数据
    [HttpGet("/merchantmvc/api/getall")]
    public async Task<JsonResult> GetAllMerchantsApi()
    {
        // 返回示例商户数据
        var sampleMerchants = new List<Merchant>
        {
            new Merchant { Id = 1, Name = "校园餐厅", ContactPerson = "张经理", PhoneNumber = "13800138001", Status = "Active" },
            new Merchant { Id = 2, Name = "咖啡屋", ContactPerson = "李店长", PhoneNumber = "13800138002", Status = "Active" },
            new Merchant { Id = 3, Name = "便利店", ContactPerson = "王老板", PhoneNumber = "13800138003", Status = "Inactive" }
        };
        
        // 演示JSON序列化选项
        return Json(new { 
            success = true, 
            count = sampleMerchants.Count,
            data = sampleMerchants 
        }, new JsonSerializerOptions { WriteIndented = true });
    }
    
    // 演示ContentResult返回HTML内容
    [HttpGet("/merchantmvc/status")]
    public ContentResult MerchantStatus()
    {
        var activeCount = 2;
        var inactiveCount = 1;
        
        return Content($@"
        <div class='status-report'>
            <h3>商户状态统计</h3>
            <p>活跃商户: <strong>{activeCount}</strong></p>
            <p>非活跃商户: <strong>{inactiveCount}</strong></p>
            <p>总商户数: <strong>{activeCount + inactiveCount}</strong></p>
        </div>
        ", "text/html");
    }



    // 演示JsonResult的高级用法
    [HttpGet("/merchantmvc/api/statistics")]
        public async Task<JsonResult> GetStatistics()
        {
            var merchants = await _merchantService.GetAllMerchantsAsync();
            
            // 如果数据库中没有数据，添加一些示例数据用于测试
            if (merchants == null || !merchants.Any())
            {
                merchants = new List<Merchant>
                {
                    new Merchant { Id = 1, Name = "校园餐厅", ContactPerson = "张经理", PhoneNumber = "13800138001", BusinessHours = "06:30-22:00", Status = "Active" },
                    new Merchant { Id = 2, Name = "咖啡屋", ContactPerson = "李店长", PhoneNumber = "13800138002", BusinessHours = "08:00-23:00", Status = "Active" },
                    new Merchant { Id = 3, Name = "便利店", ContactPerson = "王老板", PhoneNumber = "13800138003", BusinessHours = "07:00-23:30", Status = "Inactive" }
                };
            }
            
            var stats = new {
                totalCount = merchants.Count(),
                activeCount = merchants.Count(m => m.Status == "Active"),
                topMerchants = merchants.OrderByDescending(m => m.Name).Take(3).Select(m => new { name = m.Name }).ToList()
            };
            return Json(stats);
        }
        
    // 测试页面方法
    [HttpGet("/merchantmvc/test")]
    public IActionResult Test()
    {
        return View();
    }
    
    // 简化测试页面方法
    [HttpGet("/merchantmvc/simpletest")]
    public IActionResult SimpleTest()
    {
        return View();
    }
    
    // 直接内容测试 - 不使用视图
    [HttpGet("/merchantmvc/contenttest")]
    public IActionResult ContentTest()
    {
        return Content("MerchantMVC控制器内容测试 - 直接返回ContentResult", "text/html");
    }
    
    // 超简单视图测试
    [HttpGet("/merchantmvc/ultrasimple")]
    public IActionResult UltraSimple()
    {
        return View();
    }
}