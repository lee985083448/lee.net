using System;

namespace SZM_2401338078.DataDemo
{
    /// <summary>
    /// 单独的EF Core模型测试程序
    /// 用于直接测试EF Core数据模型演示功能
    /// </summary>
    class TestEfCoreDemo
    {
        static void Main(string[] args)
        {
            Console.WriteLine("===== EF Core 数据模型演示测试 =====");
            Console.WriteLine();
            
            try
            {
                // 创建EF Core演示实例
                var efCoreDemo = new EfCoreDemo();
                
                // 依次运行所有演示功能
                Console.WriteLine("1. 模型定义和映射演示:");
                efCoreDemo.ModelDefinitionDemo();
                Console.WriteLine();
                
                Console.WriteLine("2. 基本CRUD操作演示:");
                efCoreDemo.BasicCrudDemo();
                Console.WriteLine();
                
                Console.WriteLine("3. 高级查询功能演示:");
                efCoreDemo.AdvancedQueryDemo();
                Console.WriteLine();
                
                Console.WriteLine("4. 数据库迁移和数据种子初始化演示:");
                efCoreDemo.MigrationAndSeedingDemo();
                Console.WriteLine();
                
                Console.WriteLine("5. 查询方法演示:");
                efCoreDemo.QueryDemo();
                Console.WriteLine();
                
                Console.WriteLine("6. 数据模型定义和映射演示:");
                efCoreDemo.ModelMappingDemo();
                
            } catch (Exception ex)
            {
                Console.WriteLine($"测试过程中发生错误: {ex.Message}");
                Console.WriteLine(ex.StackTrace);
            }
            
            Console.WriteLine();
            Console.WriteLine("演示测试完成！按任意键退出...");
            Console.ReadKey();
        }
    }
}