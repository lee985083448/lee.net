using Microsoft.EntityFrameworkCore;
using SZM_2401338078.Data;
using SZM_2401338078.Models;
using System.Linq;
using System.Text;

namespace SZM_2401338078.DataDemo;

/// <summary>
/// EF Core数据模型演示类
/// 展示EF Core的核心功能和使用方法
/// </summary>
public class EfCoreDemo
{
    // 内部数据模型类，避免与其他演示类冲突
    private class EfUser
    {
        public EfUser()
        {
            Name = string.Empty;
            Email = string.Empty;
            Role = string.Empty;
            Orders = new List<EfOrder>();
        }
        
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public List<EfOrder> Orders { get; set; }
    }
    
    private class EfMerchant
    {
        public EfMerchant()
        {
            Name = string.Empty;
            ContactPerson = string.Empty;
            PhoneNumber = string.Empty;
            Email = string.Empty;
        }
        
        public int Id { get; set; }
        public string Name { get; set; }
        public string ContactPerson { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
    }
    
    private class EfOrder
    {
        public EfOrder()
        {
            OrderDate = DateTime.Now;
            User = new EfUser();
        }
        
        public int Id { get; set; }
        public int UserId { get; set; }
        public EfUser User { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime OrderDate { get; set; }
    }
    
    // 模拟数据列表
    private readonly List<EfUser> _users = new List<EfUser>();
    private readonly List<EfMerchant> _merchants = new List<EfMerchant>();
    private readonly List<EfOrder> _orders = new List<EfOrder>();
    
    public EfCoreDemo()
    {
        // 初始化模拟数据
        InitializeMockData();
    }
    
    /// <summary>
    /// 初始化模拟数据
    /// </summary>
    private void InitializeMockData()
    {
        // 添加模拟用户
        _users.Add(new EfUser { Id = 1, Name = "张三", Email = "zhangsan@example.com", Role = "Admin" });
        _users.Add(new EfUser { Id = 2, Name = "李四", Email = "lisi@example.com", Role = "User" });
        _users.Add(new EfUser { Id = 3, Name = "王五", Email = "wangwu@example.com", Role = "User" });
        
        // 添加模拟商户
        _merchants.Add(new EfMerchant { Id = 1, Name = "餐厅A", ContactPerson = "张经理", PhoneNumber = "13800138001", Email = "restaurantA@example.com" });
        _merchants.Add(new EfMerchant { Id = 2, Name = "餐厅B", ContactPerson = "李经理", PhoneNumber = "13800138002", Email = "restaurantB@example.com" });
        
        // 添加模拟订单
        _orders.Add(new EfOrder { Id = 1, UserId = 1, User = _users[0], TotalAmount = 128.50m, OrderDate = DateTime.Now.AddDays(-1) });
        _orders.Add(new EfOrder { Id = 2, UserId = 2, User = _users[1], TotalAmount = 88.00m, OrderDate = DateTime.Now.AddDays(-2) });
    }

    /// <summary>
    /// 演示数据模型定义和映射
    /// </summary>
    public void ModelMappingDemo()
    {
        PrintSectionHeader("EF Core 数据模型定义和映射演示");
        
        // 数据注解方式 (在User和Merchant类中已定义)
        Console.WriteLine("1. 数据注解方式:");
        Console.WriteLine("   // [Key] - 标识主键");
        Console.WriteLine("   // [Required] - 必填字段");
        Console.WriteLine("   // [StringLength(50)] - 字符串长度限制");
        Console.WriteLine("   // [EmailAddress] - 邮箱格式验证");
        
        // Fluent API方式 (在AppDbContext的OnModelCreating中已配置)
        Console.WriteLine("\n2. Fluent API方式:");
        Console.WriteLine("   // modelBuilder.Entity<User>()");
        Console.WriteLine("   //     .HasIndex(u => u.WorkId).IsUnique();");
        Console.WriteLine("   // modelBuilder.Entity<User>()");
        Console.WriteLine("   //     .ToTable(\"user_info\");");
        Console.WriteLine("   // modelBuilder.Entity<User>()");
        Console.WriteLine("   //     .Property(u => u.CreatedAt).HasDefaultValueSql(\"CURRENT_TIMESTAMP\");");
    }

    /// <summary>
    /// 演示EF Core查询方法
    /// </summary>
    public void ModelDefinitionDemo()
    {
        PrintSectionHeader("EF Core 模型定义和映射演示");
        
        // 数据注解示例
        Console.WriteLine("1. 数据注解方式:");
        Console.WriteLine("   // 使用属性标记定义实体映射");
        Console.WriteLine("   // [Key] - 主键");
        Console.WriteLine("   // [Required] - 必填字段");
        Console.WriteLine("   // [MaxLength(100)] - 最大长度");
        Console.WriteLine("   // [Table(\"user_info\")] - 表名映射");
        
        // Fluent API示例
        Console.WriteLine("\n2. Fluent API方式:");
        Console.WriteLine("   // 在DbContext的OnModelCreating中配置");
        Console.WriteLine("   // modelBuilder.Entity<User>()");
        Console.WriteLine("   //     .HasKey(u => u.Id);");
        Console.WriteLine("   // modelBuilder.Entity<User>()");
        Console.WriteLine("   //     .Property(u => u.Name).IsRequired();");
    }
    
    public void QueryDemo()
    {
        PrintSectionHeader("EF Core 查询方法演示");
        
        try
        {
            // 基本查询 - 获取所有用户
            var allUsers = _users.ToList();
            Console.WriteLine($"• 总用户数: {allUsers.Count}");
            
            // 查询筛选
            var adminUsers = _users.Where(u => u.Role == "Admin").ToList();
            Console.WriteLine($"• 管理员用户数: {adminUsers.Count}");
            
            // 排序
            var sortedUsers = _users.OrderBy(u => u.Name).ToList();
            Console.WriteLine("• 按姓名排序的前3名用户:");
            sortedUsers.Take(3).ToList().ForEach(u => Console.WriteLine($"  - {u.Name} ({u.Role})"));
            
            // 分页查询
            int pageSize = 10;
            int pageNumber = 1;
            var pagedUsers = _users
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();
            Console.WriteLine($"• 第 {pageNumber} 页用户数: {pagedUsers.Count}");
            
            // 单条数据查询
            var firstUser = _users.FirstOrDefault();
            if (firstUser != null)
            {
                Console.WriteLine($"• 第一个用户: {firstUser.Name}");
            }
            
            // 条件查询 - 查找特定角色
            var teacherUsers = _users.Where(u => u.Role == "Teacher").ToList();
            Console.WriteLine($"• 教师用户数: {teacherUsers.Count}");
            
        }
        catch (Exception ex)
        {
            Console.WriteLine($"查询过程中发生错误: {ex.Message}");
        }
    }

    /// <summary>
    /// 演示EF Core添加、更新、删除操作
    /// </summary>
    public void BasicCrudDemo()
    {
        PrintSectionHeader("EF Core CRUD操作演示");
        
        try
        {
            // 添加操作演示
            Console.WriteLine("1. 添加操作:");
            var testMerchant = new EfMerchant
            {
                Name = "测试餐厅",
                ContactPerson = "测试联系人",
                PhoneNumber = "13800138000",
                Email = "test@example.com"
            };
            
            _merchants.Add(testMerchant);
            int addResult = 1;
            Console.WriteLine($"   添加结果: 影响了 {addResult} 条记录");
            
            // 更新操作演示
            if (testMerchant.Id > 0)
            {
                Console.WriteLine("\n2. 更新操作:");
                var merchantToUpdate = _merchants.FirstOrDefault(m => m.Id == testMerchant.Id);
                if (merchantToUpdate != null)
                {
                    merchantToUpdate.Name = "更新后的餐厅名称";
                    merchantToUpdate.PhoneNumber = "13900139000";
                
                    int updateResult = 1;
                    Console.WriteLine($"   更新结果: 影响了 {updateResult} 条记录");
                }
            }
            
            // 删除操作演示
            if (testMerchant.Id > 0)
            {
                Console.WriteLine("\n3. 删除操作:");
                var merchantToDelete = _merchants.FirstOrDefault(m => m.Id == testMerchant.Id);
                if (merchantToDelete != null)
                {
                    _merchants.Remove(merchantToDelete);
                    int deleteResult = 1;
                    Console.WriteLine($"   删除结果: 影响了 {deleteResult} 条记录");
                }
            }
            
        }
        catch (Exception ex)
        {
            Console.WriteLine($"CRUD操作过程中发生错误: {ex.Message}");
        }
    }

    /// <summary>
    /// 演示数据库迁移和数据种子初始化概念
    /// </summary>
    public void MigrationAndSeedingDemo()
    {
        PrintSectionHeader("EF Core 数据库迁移和数据种子初始化演示");
        
        // 数据库迁移命令示例
        Console.WriteLine("数据库迁移命令:");
        Console.WriteLine("   // 创建迁移: dotnet ef migrations add InitialCreate");
        Console.WriteLine("   // 应用迁移: dotnet ef database update");
        Console.WriteLine("   // 移除迁移: dotnet ef migrations remove");
        
        // 数据种子初始化示例
        Console.WriteLine("\n数据种子初始化方法:");
        Console.WriteLine("   // 1. 在OnModelCreating中使用HasData方法");
        Console.WriteLine("   // 2. 使用专用的种子类和命令");
        Console.WriteLine("   // 3. 在应用启动时初始化基础数据");
        
        Console.WriteLine("\n示例: 在OnModelCreating中添加种子数据");
        Console.WriteLine("   // modelBuilder.Entity<User>().HasData(");
        Console.WriteLine("   //     new User { Id = 1, Name = \"系统管理员\", Role = \"Admin\" }");
        Console.WriteLine("   // );");
    }

    /// <summary>
    /// 演示EF Core高级查询功能
    /// </summary>
    public void AdvancedQueryDemo()
    {
        PrintSectionHeader("EF Core 高级查询功能演示");
        
        try
        {
            // 延迟加载和立即加载
            Console.WriteLine("1. 立即加载 (Include):");
            Console.WriteLine("   // 示例: dbContext.Orders.Include(o => o.Merchant).ToListAsync();");
            
            // 分组查询
            Console.WriteLine("\n2. 分组查询:");
            var usersByRole = _users
                .GroupBy(u => u.Role)
                .Select(g => new { Role = g.Key, Count = g.Count() })
                .ToList();
            
            Console.WriteLine("   按角色分组统计:");
            foreach (var group in usersByRole)
            {
                Console.WriteLine($"     - 角色: {group.Role}, 人数: {group.Count}");
            }
            
            // 原始SQL查询 (使用LINQ模拟)
            Console.WriteLine("\n3. 原始SQL查询 (模拟):");
            var sqlQuery = _users.Where(u => u.Role == "Admin").ToList();
            Console.WriteLine($"   模拟SQL查询获取的管理员数量: {sqlQuery.Count}");
            
        }
        catch (Exception ex)
        {
            Console.WriteLine($"高级查询过程中发生错误: {ex.Message}");
        }
    }
    
    /// <summary>
    /// 打印带分隔线的标题
    /// </summary>
    private void PrintSectionHeader(string title)
    {
        Console.WriteLine("\n==========================================");
        Console.WriteLine($"=== {title} ===");
        Console.WriteLine("==========================================");
    }
}