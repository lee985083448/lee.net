using System;
using System.Threading.Tasks;

namespace SZM_2401338078.DataDemo
{
    /// <summary>
    /// 数据演示程序入口
    /// 用于展示LINQ、EF Core、Dapper和数据验证等功能
    /// </summary>
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("===== .NET 数据访问和验证演示 =====");
            Console.WriteLine();

            try
            {
                // 循环展示所有演示功能
                while (true)
                {
                    ShowMenu();
                    var choice = Console.ReadLine();
                    Console.WriteLine();

                    switch (choice)
                    {
                        case "1":
                            RunLinqDemo();
                            break;
                        case "2":
                            RunEfCoreDemo();
                            break;
                        case "3":
                            RunDapperDemo();
                            break;
                        case "4":
                            RunDataValidationDemo();
                            break;
                        case "5":
                            RunFluentValidationDemo();
                            break;
                        case "0":
                            Console.WriteLine("程序已退出。");
                            return;
                        default:
                            Console.WriteLine("无效选择，请重新输入。");
                            break;
                    }

                    Console.WriteLine();
                    Console.WriteLine("按任意键继续...");
                    Console.ReadKey();
                    Console.Clear();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"发生错误: {ex.Message}");
                Console.WriteLine(ex.StackTrace);
                Console.ReadKey();
            }
        }

        /// <summary>
        /// 显示主菜单
        /// </summary>
        static void ShowMenu()
        {
            Console.WriteLine("请选择要演示的功能:");
            Console.WriteLine("1. LINQ 数据模型演示");
            Console.WriteLine("2. EF Core 模型演示");
            Console.WriteLine("3. Dapper 应用演示");
            Console.WriteLine("4. 数据验证和数据注解演示");
            Console.WriteLine("5. Fluent 验证框架演示");
            Console.WriteLine("0. 退出程序");
            Console.Write("请输入选择 (0-5): ");
        }

        /// <summary>
        /// 运行LINQ演示
        /// </summary>
        static void RunLinqDemo()
        {
            Console.WriteLine("=== LINQ 数据模型演示 ===");
            Console.WriteLine();

            var linqDemo = new LinqDemo();
            
            // 基础查询演示
            Console.WriteLine("1. 基础查询操作 (Where, Select, OrderBy, GroupBy):");
            linqDemo.BasicQueryDemo();
            Console.WriteLine();

            // 连接操作演示
            Console.WriteLine("2. 数据连接操作 (Join, GroupJoin):");
            linqDemo.JoinDemo();
            Console.WriteLine();

            // 聚合操作演示
            Console.WriteLine("3. 聚合函数操作 (Count, Max, Min, Any, All):");
            linqDemo.AggregateDemo();
            Console.WriteLine();

            // 不同数据源演示
            Console.WriteLine("4. 不同数据源兼容性 (LINQ to Objects, LINQ to SQL, LINQ to Entities):");
            linqDemo.DifferentDataSourcesDemo();
        }

        /// <summary>
        /// 运行EF Core演示
        /// </summary>
        static void RunEfCoreDemo()
        {
            Console.WriteLine("=== EF Core 模型演示 ===");
            Console.WriteLine();

            var efCoreDemo = new EfCoreDemo();
            
            // 模型定义和映射演示
            Console.WriteLine("1. 模型定义和映射 (数据注解与Fluent API):");
            efCoreDemo.ModelDefinitionDemo();
            Console.WriteLine();

            // 基本CRUD操作演示
            Console.WriteLine("2. 基本CRUD操作 (添加、查询、更新、删除):");
            efCoreDemo.BasicCrudDemo();
            Console.WriteLine();

            // 高级查询演示
            Console.WriteLine("3. 高级查询操作 (筛选、排序、分页、投影):");
            efCoreDemo.AdvancedQueryDemo();
            Console.WriteLine();

            // 数据库迁移演示
            Console.WriteLine("4. 数据库迁移和数据种子初始化:");
            efCoreDemo.MigrationAndSeedingDemo();
        }

        /// <summary>
        /// 运行Dapper演示
        /// </summary>
        static void RunDapperDemo()
        {
            Console.WriteLine("=== Dapper 应用演示 ===");
            Console.WriteLine();

            var dapperDemo = new DapperDemo();
            
            // 配置和基础查询演示
            Console.WriteLine("1. 配置和基本查询操作:");
            dapperDemo.BasicQueryDemo();
            Console.WriteLine();

            // 参数化查询演示
            Console.WriteLine("2. 参数化查询和安全操作:");
            dapperDemo.ParameterizedQueryDemo();
            Console.WriteLine();

            // 多表查询演示
            Console.WriteLine("3. 多表查询和复杂数据获取:");
            dapperDemo.MultiTableQueryDemo();
            Console.WriteLine();

            // CRUD操作演示
            Console.WriteLine("4. 基本CRUD操作:");
            dapperDemo.CrudOperationsDemo();
            Console.WriteLine();

            // 高级功能演示
            Console.WriteLine("5. 高级功能 (事务处理、分页查询、存储过程):");
            dapperDemo.AdvancedFeaturesDemo();
        }

        /// <summary>
        /// 运行数据验证演示
        /// </summary>
        static void RunDataValidationDemo()
        {
            Console.WriteLine("=== 数据验证和数据注解演示 ===");
            Console.WriteLine();

            var validationDemo = new DataValidationDemo();
            
            // 基本验证注解演示
            Console.WriteLine("1. 常用数据验证注解:");
            validationDemo.BasicValidationAttributesDemo();
            Console.WriteLine();

            // 验证过程演示
            Console.WriteLine("2. 数据验证过程和结果处理:");
            validationDemo.ValidationProcessDemo();
            Console.WriteLine();

            // 自定义验证器演示
            Console.WriteLine("3. 自定义数据验证注解:");
            validationDemo.CustomValidationAttributeDemo();
            Console.WriteLine();

            // 错误处理演示
            Console.WriteLine("4. 验证错误信息处理技巧:");
            validationDemo.ValidationErrorHandlingDemo();
        }

        /// <summary>
        /// 运行Fluent验证演示
        /// </summary>
        static void RunFluentValidationDemo()
        {
            Console.WriteLine("=== Fluent 验证框架演示 ===");
            Console.WriteLine();

            var fluentDemo = new FluentValidationDemo();
            
            // 基本语法演示
            Console.WriteLine("1. Fluent验证框架基本语法:");
            fluentDemo.BasicSyntaxDemo();
            Console.WriteLine();

            // 常用验证规则演示
            Console.WriteLine("2. 常用验证规则和验证器:");
            fluentDemo.CommonValidationRulesDemo();
            Console.WriteLine();

            // 自定义验证规则演示
            Console.WriteLine("3. 自定义验证规则和验证器:");
            fluentDemo.CustomValidationRulesDemo();
            Console.WriteLine();

            // 多字段验证演示
            Console.WriteLine("4. 多字段关系验证:");
            fluentDemo.MultiFieldValidationDemo();
            Console.WriteLine();

            // 错误消息自定义演示
            Console.WriteLine("5. 错误消息自定义和国际化:");
            fluentDemo.ErrorMessageCustomizationDemo();
        }
    }
}