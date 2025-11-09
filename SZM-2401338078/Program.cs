using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Pomelo.EntityFrameworkCore.MySql.Infrastructure;
using SZM_2401338078.Data;
using SZM_2401338078.Services;
using FluentValidation;
using SZM_2401338078.FluentValidators;

var builder = WebApplication.CreateBuilder(args);

// 添加数据库上下文，使用MySQL并从配置文件读取连接字符串
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("DefaultConnection"))
    ));

// 添加服务
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IMerchantService, MerchantService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<JwtService>();
builder.Services.AddScoped<IJwtService, JwtService>();

// 添加控制器和视图
builder.Services.AddControllersWithViews();
// 添加Razor Pages支持
builder.Services.AddRazorPages();

// 添加CORS策略
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// 添加Swagger支持
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "SZM API", Version = "v1" });
});

// 注册Fluent验证服务（简化版本，移除需要额外包的扩展方法）
// builder.Services.AddValidatorsFromAssemblyContaining<UserValidator>();
// builder.Services.AddFluentValidationAutoValidation();
// builder.Services.AddFluentValidationClientsideAdapters();

// 添加控制器和视图时启用Fluent验证
builder.Services.AddControllersWithViews();
// 移除需要FluentValidation.AspNetCore包的扩展方法
// .AddFluentValidation(options =>
// {
//     options.RegisterValidatorsFromAssemblyContaining<UserValidator>();
//     options.AutomaticValidationEnabled = true;
//     options.ValidatorOptions.CascadeMode = CascadeMode.Stop;
// });

var app = builder.Build();

// 检查数据库连接状态
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var dbContext = services.GetRequiredService<AppDbContext>();
        // 测试数据库连接
        var canConnect = dbContext.Database.CanConnect();
        Console.WriteLine($"数据库连接状态: {(canConnect ? "成功" : "失败")}");
        
        // 注意：自动迁移暂时注释掉，因为存在迁移脚本问题
        // dbContext.Database.Migrate();
        // 如果需要应用迁移，建议使用命令行工具：dotnet ef database update
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "数据库连接测试过程中发生错误");
        Console.WriteLine($"数据库连接错误: {ex.Message}");
    }
}

// 配置中间件
// 启用静态文件（应该在路由之前）
app.UseStaticFiles();

// 启用CORS
app.UseCors("AllowAll");

// 启用Swagger UI
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "SZM API V1");
    });
}

// 路由和授权
app.UseRouting();
app.UseAuthorization();

// 使用Endpoints配置所有路由
app.UseEndpoints(endpoints =>
{
    // 映射控制器路由
    endpoints.MapControllerRoute(
        name: "default",
        pattern: "{controller=Staff}/{action=Index}/{id?}");
    
    // 映射Razor Pages
    endpoints.MapRazorPages();
});

app.Run();
