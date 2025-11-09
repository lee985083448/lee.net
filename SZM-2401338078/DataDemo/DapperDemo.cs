using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace SZM_2401338078.DataDemo
{
    // 本地定义的数据模型类，用于演示
    public class User
    {
        public User()
        {
            Name = string.Empty;
            Email = string.Empty;
            Role = string.Empty;
            Orders = new List<Order>();
        }
        
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public List<Order> Orders { get; set; }
        public Merchant Merchant { get; set; }
    }
    
    public class Merchant
    {
        public Merchant()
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
    
    public class Order
    {
        public Order()
        {
            OrderNumber = string.Empty;
            OrderDate = DateTime.Now;
        }
        
        public int Id { get; set; }
        public int UserId { get; set; }
        public string OrderNumber { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime OrderDate { get; set; }
    }
    /// <summary>
    /// Dapper 应用演示类
    /// 展示Dapper ORM框架的基本用法、查询技巧和高级功能
    /// </summary>
    public class DapperDemo
    {
        /// <summary>
        /// Dapper简介和配置演示
        /// </summary>
        public void BasicQueryDemo()
        {
            Console.WriteLine("=== Dapper 配置和基本查询操作 ===");
            Console.WriteLine();
            
            Console.WriteLine("1. Dapper简介:");
            Console.WriteLine("   - Dapper是一个轻量级ORM框架，被称为'King of Micro ORM'");
            Console.WriteLine("   - 是Stack Overflow开发的开源项目");
            Console.WriteLine("   - 性能接近ADO.NET原生查询");
            Console.WriteLine();
            
            Console.WriteLine("2. 安装方法:");
            Console.WriteLine("   // 通过NuGet安装");
            Console.WriteLine("   // dotnet add package Dapper");
            Console.WriteLine();
            
            Console.WriteLine("3. 基本配置:");
            Console.WriteLine("   // 连接字符串配置");
            Console.WriteLine("   // string connectionString = Configuration.GetConnectionString(\"DefaultConnection\");");
            Console.WriteLine();
            
            Console.WriteLine("4. 基本查询示例:");
            Console.WriteLine("   // using IDbConnection db = new SqlConnection(connectionString);");
            Console.WriteLine("   // var users = db.Query<User>(\"SELECT * FROM user_info\");");
            Console.WriteLine();
            
            // 模拟数据演示
            Console.WriteLine("5. 模拟查询结果:");
            var mockUsers = GetMockUsers();
            foreach (var user in mockUsers.Take(3))
            {
                Console.WriteLine($"   - ID: {user.Id}, 姓名: {user.Name}, 邮箱: {user.Email}");
            }
        }

        /// <summary>
        /// 参数化查询和安全操作演示
        /// </summary>
        public void ParameterizedQueryDemo()
        {
            Console.WriteLine("\n=== 参数化查询和安全操作 ===");
            Console.WriteLine();
            
            Console.WriteLine("1. 命名参数:");
            Console.WriteLine("   // var user = db.QueryFirstOrDefault<User>(");
            Console.WriteLine("   //     \"SELECT * FROM user_info WHERE id = @Id\",");
            Console.WriteLine("   //     new { Id = 1 }");
            Console.WriteLine("   // );");
            Console.WriteLine();
            
            Console.WriteLine("2. 多参数查询:");
            Console.WriteLine("   // var users = db.Query<User>(");
            Console.WriteLine("   //     \"SELECT * FROM user_info WHERE age > @MinAge AND department = @Department\",");
            Console.WriteLine("   //     new { MinAge = 18, Department = \"IT\" }");
            Console.WriteLine("   // );");
            Console.WriteLine();
            
            Console.WriteLine("3. 列表参数(IN查询):");
            Console.WriteLine("   // var userIds = new[] { 1, 2, 3, 4, 5 };");
            Console.WriteLine("   // var users = db.Query<User>(");
            Console.WriteLine("   //     \"SELECT * FROM user_info WHERE id IN @Ids\",");
            Console.WriteLine("   //     new { Ids = userIds }");
            Console.WriteLine("   // );");
            Console.WriteLine();
            
            Console.WriteLine("4. 动态参数:");
            Console.WriteLine("   // var dynamicParams = new DynamicParameters();");
            Console.WriteLine("   // dynamicParams.Add(\"@Name\", name, DbType.String);");
            Console.WriteLine("   // dynamicParams.Add(\"@Age\", age, DbType.Int32);");
            Console.WriteLine("   // var users = db.Query<User>(\"sp_GetUsers\", dynamicParams, commandType: CommandType.StoredProcedure);");
        }

        /// <summary>
        /// 多表查询和复杂数据获取演示
        /// </summary>
        public void MultiTableQueryDemo()
        {
            Console.WriteLine("\n=== 多表查询和复杂数据获取 ===");
            Console.WriteLine();
            
            Console.WriteLine("1. 简单连接查询:");
            Console.WriteLine("   // var query = \"SELECT u.*, m.* FROM user_info u JOIN merchant_info m ON u.id = m.owner_id WHERE u.id = @UserId\";\n");
            Console.WriteLine("   // var result = db.Query<User, Merchant, User>(");
            Console.WriteLine("   //     query,");
            Console.WriteLine("   //     (user, merchant) => {");
            Console.WriteLine("   //         user.Merchant = merchant;");
            Console.WriteLine("   //         return user;");
            Console.WriteLine("   //     },");
            Console.WriteLine("   //     new { UserId = 1 }");
            Console.WriteLine("   // );");
            Console.WriteLine();
            
            Console.WriteLine("2. 多映射查询:");
            Console.WriteLine("   // var query = \"SELECT u.*, o.* FROM user_info u JOIN order_info o ON u.id = o.user_id WHERE u.id = @UserId\";\n");
            Console.WriteLine("   // var lookup = new Dictionary<int, User>();");
            Console.WriteLine("   // var users = db.Query<User, Order, User>(");
            Console.WriteLine("   //     query,");
            Console.WriteLine("   //     (user, order) => {");
            Console.WriteLine("   //         if (!lookup.TryGetValue(user.Id, out var userEntry)) {");
            Console.WriteLine("   //             userEntry = user;");
            Console.WriteLine("   //             userEntry.Orders = new List<Order>();");
            Console.WriteLine("   //             lookup.Add(userEntry.Id, userEntry);");
            Console.WriteLine("   //         }");
            Console.WriteLine("   //         userEntry.Orders.Add(order);");
            Console.WriteLine("   //         return userEntry;");
            Console.WriteLine("   //     },");
            Console.WriteLine("   //     new { UserId = 1 }");
            Console.WriteLine("   // ).Distinct().ToList();");
        }

        /// <summary>
        /// CRUD操作演示
        /// </summary>
        public void CrudOperationsDemo()
        {
            Console.WriteLine("\n=== 基本CRUD操作 ===");
            Console.WriteLine();
            
            Console.WriteLine("1. 创建操作 (Insert):");
            Console.WriteLine("   // var sql = \"INSERT INTO user_info (name, email, age) VALUES (@Name, @Email, @Age); SELECT CAST(SCOPE_IDENTITY() as int)\";\n");
            Console.WriteLine("   // var newId = db.QuerySingle<int>(sql, new {");
            Console.WriteLine("   //     Name = \"张三\",");
            Console.WriteLine("   //     Email = \"zhangsan@example.com\",");
            Console.WriteLine("   //     Age = 25");
            Console.WriteLine("   // });");
            Console.WriteLine();
            
            Console.WriteLine("2. 读取操作 (Select):");
            Console.WriteLine("   // var allUsers = db.Query<User>(\"SELECT * FROM user_info\");");
            Console.WriteLine("   // var user = db.QueryFirstOrDefault<User>(\"SELECT * FROM user_info WHERE id = @Id\", new { Id = 1 });");
            Console.WriteLine("   // var userCount = db.ExecuteScalar<int>(\"SELECT COUNT(*) FROM user_info\");");
            Console.WriteLine();
            
            Console.WriteLine("3. 更新操作 (Update):");
            Console.WriteLine("   // var sql = \"UPDATE user_info SET name = @Name, age = @Age WHERE id = @Id\";\n");
            Console.WriteLine("   // var rowsAffected = db.Execute(sql, new {");
            Console.WriteLine("   //     Id = 1,");
            Console.WriteLine("   //     Name = \"李四\",");
            Console.WriteLine("   //     Age = 26");
            Console.WriteLine("   // });");
            Console.WriteLine();
            
            Console.WriteLine("4. 删除操作 (Delete):");
            Console.WriteLine("   // var rowsAffected = db.Execute(\"DELETE FROM user_info WHERE id = @Id\", new { Id = 1 });");
            Console.WriteLine();
            
            // 模拟CRUD结果
            Console.WriteLine("5. 模拟CRUD操作结果:");
            Console.WriteLine("   - 创建: 成功添加用户，ID = 101");
            Console.WriteLine("   - 读取: 获取到3条用户记录");
            Console.WriteLine("   - 更新: 成功更新1条记录");
            Console.WriteLine("   - 删除: 成功删除1条记录");
        }

        /// <summary>
        /// 高级功能演示
        /// </summary>
        public void AdvancedFeaturesDemo()
        {
            Console.WriteLine("\n=== 高级功能 ===");
            Console.WriteLine();
            
            Console.WriteLine("1. 事务处理:");
            Console.WriteLine("   // using IDbTransaction transaction = db.BeginTransaction();");
            Console.WriteLine("   // try\n   // {\n   //     db.Execute(\"INSERT INTO user_info (name) VALUES (@Name)\", new { Name = \"测试\" }, transaction);\n   //     db.Execute(\"UPDATE merchant_info SET status = @Status WHERE owner_id = @UserId\", new { Status = 1, UserId = 1 }, transaction);\n   //     transaction.Commit();\n   // }\n   // catch\n   // {\n   //     transaction.Rollback();\n   //     throw;\n   // }");
            Console.WriteLine();
            
            Console.WriteLine("2. 分页查询:");
            Console.WriteLine("   // int pageNumber = 1;");
            Console.WriteLine("   // int pageSize = 10;");
            Console.WriteLine("   // var sql = \"SELECT * FROM user_info ORDER BY id OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY\";\n");
            Console.WriteLine("   // var users = db.Query<User>(sql, new {");
            Console.WriteLine("   //     Offset = (pageNumber - 1) * pageSize,");
            Console.WriteLine("   //     PageSize = pageSize");
            Console.WriteLine("   // });");
            Console.WriteLine();
            
            Console.WriteLine("3. 存储过程调用:");
            Console.WriteLine("   // 无参数存储过程");
            Console.WriteLine("   // var users = db.Query<User>(\"sp_GetAllUsers\", commandType: CommandType.StoredProcedure);");
            Console.WriteLine();
            Console.WriteLine("   // 带参数存储过程");
            Console.WriteLine("   // var users = db.Query<User>(\"sp_GetUsersByDepartment\", new { Department = \"IT\" }, commandType: CommandType.StoredProcedure);");
            Console.WriteLine();
            
            Console.WriteLine("4. 多结果集查询:");
            Console.WriteLine("   // using (var multi = db.QueryMultiple(\"sp_GetUserAndOrders\", new { UserId = 1 }, commandType: CommandType.StoredProcedure))");
            Console.WriteLine("   // {\n   //     var user = multi.ReadSingle<User>();\n   //     var orders = multi.Read<Order>().ToList();\n   //     user.Orders = orders;\n   // }");
            Console.WriteLine();
            
            Console.WriteLine("5. 类型映射:");
            Console.WriteLine("   // Dapper默认会自动映射属性名和列名");
            Console.WriteLine("   // 对于不匹配的列名，可以使用列别名或自定义映射");
            Console.WriteLine("   // SELECT user_name as Name, user_email as Email FROM users");
        }

        // 获取模拟用户数据
        private List<User> GetMockUsers()
        {
            return new List<User>
            {
                new User { Id = 1, Name = "张三", Email = "zhangsan@example.com" },
                new User { Id = 2, Name = "李四", Email = "lisi@example.com" },
                new User { Id = 3, Name = "王五", Email = "wangwu@example.com" },
                new User { Id = 4, Name = "赵六", Email = "zhaoliu@example.com" },
                new User { Id = 5, Name = "钱七", Email = "qianqi@example.com" }
            };
        }
    }
}