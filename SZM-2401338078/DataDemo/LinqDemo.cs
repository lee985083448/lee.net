using System;
using System.Collections.Generic;
using System.Linq;
using RoleBasedAuthSystem.Models;

namespace SZM_2401338078.DataDemo
{
    /// <summary>
    /// LINQ数据模型演示类
    /// 展示常用的LINQ查询语法和操作符
    /// </summary>
    public class LinqDemo
    {
        private readonly List<User> _users = new List<User>
        {
            new User { Id = 1, Name = "张三", Email = "zhangsan@example.com", Role = "Admin" },
            new User { Id = 2, Name = "李四", Email = "lisi@example.com", Role = "Teacher" },
            new User { Id = 3, Name = "王五", Email = "wangwu@example.com", Role = "Merchant" },
            new User { Id = 4, Name = "赵六", Email = "zhaoliu@example.com", Role = "User" },
            new User { Id = 5, Name = "钱七", Email = "qianqi@example.com", Role = "Teacher" }
        };

        private readonly List<Merchant> _merchants = new List<Merchant>
        {
            new Merchant { Id = 1, Name = "餐厅A", ContactPerson = "张三", PhoneNumber = "13800138001" },
            new Merchant { Id = 2, Name = "餐厅B", ContactPerson = "李四", PhoneNumber = "13900139002" },
            new Merchant { Id = 3, Name = "餐厅C", ContactPerson = "王五", PhoneNumber = "13700137003" }
        };

        /// <summary>
        /// 演示基本的LINQ查询语法
        /// </summary>
        public void BasicQueryDemo()
        {
            Console.WriteLine("=== 基本LINQ查询演示 ===");
            
            // Where操作符 - 筛选数据
            var adminUsers = _users.Where(u => u.Role == "Admin").ToList();
            Console.WriteLine($"管理员用户数量: {adminUsers.Count}");
            
            // Select操作符 - 投影数据
            var userNames = _users.Select(u => u.Name).ToList();
            Console.WriteLine("所有用户姓名: " + string.Join(", ", userNames));
            
            // OrderBy操作符 - 排序数据
            var sortedUsers = _users.OrderBy(u => u.Name).ToList();
            Console.WriteLine("按姓名排序的用户: ");
            sortedUsers.ForEach(u => Console.WriteLine($"{u.Name} - {u.Role}"));
            
            // GroupBy操作符 - 分组数据
            var usersByRole = _users.GroupBy(u => u.Role);
            Console.WriteLine("按角色分组的用户: ");
            foreach (var group in usersByRole)
            {
                Console.WriteLine($"角色: {group.Key}, 人数: {group.Count()}");
                foreach (var user in group)
                {
                    Console.WriteLine($"  - {user.Name}");
                }
            }
        }

        /// <summary>
        /// 演示LINQ连接操作
        /// </summary>
        public void JoinDemo()
        {
            Console.WriteLine("\n=== LINQ连接操作演示 ===");
            
            // Join操作 - 内连接
            var userMerchantJoin = from user in _users
                                  join merchant in _merchants on user.Name equals merchant.ContactPerson
                                  select new 
                                  {
                                      UserName = user.Name,
                                      UserRole = user.Role,
                                      MerchantName = merchant.Name,
                                      PhoneNumber = merchant.PhoneNumber
                                  };
            
            Console.WriteLine("用户和商户内连接结果: ");
            foreach (var item in userMerchantJoin)
            {
                Console.WriteLine($"{item.UserName} ({item.UserRole}) - {item.MerchantName} ({item.PhoneNumber})");
            }
            
            // GroupJoin操作 - 左连接
            var userMerchantGroupJoin = from user in _users
                                        join merchant in _merchants on user.Name equals merchant.ContactPerson into merchantGroup
                                        select new
                                        {
                                            UserName = user.Name,
                                            UserRole = user.Role,
                                            Merchants = merchantGroup.ToList()
                                        };
            
            Console.WriteLine("\n用户和商户左连接结果: ");
            foreach (var item in userMerchantGroupJoin)
            {
                Console.WriteLine($"{item.UserName} ({item.UserRole}):");
                if (item.Merchants.Any())
                {
                    foreach (var merchant in item.Merchants)
                    {
                        Console.WriteLine($"  - {merchant.Name} ({merchant.PhoneNumber})");
                    }
                }
                else
                {
                    Console.WriteLine("  - 无关联商户");
                }
            }
        }

        /// <summary>
        /// 演示LINQ聚合操作
        /// </summary>
        public void AggregateDemo()
        {
            Console.WriteLine("\n=== LINQ聚合操作演示 ===");
            
            // 计数
            int totalUsers = _users.Count();
            int teacherCount = _users.Count(u => u.Role == "Teacher");
            
            Console.WriteLine($"总用户数: {totalUsers}");
            Console.WriteLine($"教师用户数: {teacherCount}");
            
            // 最大值、最小值
            int maxId = _users.Max(u => u.Id);
            int minId = _users.Min(u => u.Id);
            
            Console.WriteLine($"最大用户ID: {maxId}");
            Console.WriteLine($"最小用户ID: {minId}");
            
            // Any和All操作符
            bool hasAdmin = _users.Any(u => u.Role == "Admin");
            bool allHaveEmail = _users.All(u => !string.IsNullOrEmpty(u.Email));
            
            Console.WriteLine($"是否有管理员: {hasAdmin}");
            Console.WriteLine($"是否所有用户都有邮箱: {allHaveEmail}");
        }

        /// <summary>
        /// 演示不同数据源的LINQ兼容性
        /// </summary>
        public void DifferentDataSourcesDemo()
        {
            Console.WriteLine("\n=== 不同数据源的LINQ兼容性演示 ===");
            
            // LINQ to Objects - 对内存集合的操作
            Console.WriteLine("LINQ to Objects (内存集合):");
            var firstUser = _users.FirstOrDefault();
            Console.WriteLine($"第一个用户: {firstUser?.Name}");
            
            // LINQ to Entities (EF Core) - 实际使用时通过DbContext
            Console.WriteLine("\nLINQ to Entities (EF Core):");
            Console.WriteLine("// 示例: dbContext.Users.Where(u => u.Role == \"Admin\").ToList();");
            
            // LINQ to SQL - 传统的LINQ to SQL
            Console.WriteLine("\nLINQ to SQL:");
            Console.WriteLine("// 示例: dataContext.Users.Where(u => u.CreatedAt > DateTime.Now.AddDays(-7)).ToList();");
        }
    }
}