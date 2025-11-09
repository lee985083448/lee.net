using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Infrastructure;
using SZM_2401338078.Data;

namespace SZM_2401338078;

class DatabaseTest
{
    public static async Task TestDatabaseConnection()
    {
        // 创建数据库上下文选项，使用MySQL
        var connectionString = "server=localhost;port=3306;user=admin;password=password;database=example_db";
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseMySql(connectionString, ServerVersion.AutoDetect(connectionString))
            .Options;

        using (var context = new AppDbContext(options))
        {
            try
            {
                await context.Database.EnsureCreatedAsync();
                Console.WriteLine("数据库连接成功！");
            }
            catch (Exception ex)
            {
                Console.WriteLine("数据库连接失败: " + ex.Message);
            }
        }
    }
}