using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SZM_2401338078.DataDemo;
using System.Text;

namespace SZM_2401338078.Controllers;

/// <summary>
/// 数据演示控制器
/// 用于通过Web API方式展示DataDemo中的各种数据访问和验证演示功能
/// </summary>
[Route("api/[controller]")]
[ApiController]
[AllowAnonymous] // 允许匿名访问，方便演示
public class DataDemoController : ControllerBase
{
    /// <summary>
    /// 测试端点，验证控制器是否正常工作
    /// </summary>
    /// <returns>控制器状态信息</returns>
    [HttpGet("test")]
    public IActionResult Test()
    {
        return Ok(new { 
            Status = "Success", 
            Message = "DataDemo控制器正常工作",
            AvailableEndpoints = new string[] {
                "/api/DataDemo/test",
                "/api/DataDemo/efcore",
                "/api/DataDemo/linq",
                "/api/DataDemo/dapper",
                "/api/DataDemo/validation",
                "/api/DataDemo/fluent"
            }
        });
    }

    /// <summary>
    /// 获取EF Core模型演示结果
    /// </summary>
    /// <returns>EF Core模型演示的文本输出</returns>
    [HttpGet("efcore")]
    public IActionResult GetEfCoreDemo()
    {
        try
        {
            // 重定向控制台输出到StringBuilder
            var originalOutput = Console.Out;
            var stringBuilder = new StringBuilder();
            using (var stringWriter = new StringWriter(stringBuilder))
            {
                Console.SetOut(stringWriter);
                
                // 创建并运行EF Core演示
                var efCoreDemo = new EfCoreDemo();
                
                // 运行所有演示方法，移除重复的ModelMappingDemo方法
                efCoreDemo.ModelDefinitionDemo();
                efCoreDemo.BasicCrudDemo();
                efCoreDemo.AdvancedQueryDemo();
                efCoreDemo.MigrationAndSeedingDemo();
                efCoreDemo.QueryDemo();
                
                // 恢复原始输出
                Console.SetOut(originalOutput);
            }
            
            return Ok(new {
                DemoType = "EF Core 模型演示",
                Output = stringBuilder.ToString()
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new {
                Error = "演示过程中发生错误",
                Message = ex.Message
            });
        }
    }

    /// <summary>
    /// 获取LINQ演示结果
    /// </summary>
    /// <returns>LINQ演示的文本输出</returns>
    [HttpGet("linq")]
    public IActionResult GetLinqDemo()
    {
        try
        {
            // 重定向控制台输出到StringBuilder
            var originalOutput = Console.Out;
            var stringBuilder = new StringBuilder();
            using (var stringWriter = new StringWriter(stringBuilder))
            {
                Console.SetOut(stringWriter);
                
                // 创建并运行LINQ演示
                var linqDemo = new LinqDemo();
                
                // 运行所有演示方法
                linqDemo.BasicQueryDemo();
                linqDemo.JoinDemo();
                linqDemo.AggregateDemo();
                linqDemo.DifferentDataSourcesDemo();
                
                // 恢复原始输出
                Console.SetOut(originalOutput);
            }
            
            return Ok(new {
                DemoType = "LINQ 数据模型演示",
                Output = stringBuilder.ToString()
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new {
                Error = "演示过程中发生错误",
                Message = ex.Message
            });
        }
    }

    /// <summary>
    /// 获取Dapper演示结果
    /// </summary>
    /// <returns>Dapper演示的文本输出</returns>
    [HttpGet("dapper")]
    public IActionResult GetDapperDemo()
    {
        try
        {
            // 重定向控制台输出到StringBuilder
            var originalOutput = Console.Out;
            var stringBuilder = new StringBuilder();
            using (var stringWriter = new StringWriter(stringBuilder))
            {
                Console.SetOut(stringWriter);
                
                // 创建并运行Dapper演示
                var dapperDemo = new DapperDemo();
                
                // 运行所有演示方法
                dapperDemo.BasicQueryDemo();
                dapperDemo.ParameterizedQueryDemo();
                dapperDemo.MultiTableQueryDemo();
                dapperDemo.CrudOperationsDemo();
                
                // 恢复原始输出
                Console.SetOut(originalOutput);
            }
            
            return Ok(new {
                DemoType = "Dapper 应用演示",
                Output = stringBuilder.ToString()
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new {
                Error = "演示过程中发生错误",
                Message = ex.Message
            });
        }
    }

    /// <summary>
    /// 获取数据验证演示结果
    /// </summary>
    /// <returns>数据验证演示的文本输出</returns>
    [HttpGet("validation")]
    public IActionResult GetDataValidationDemo()
    {
        try
        {
            // 重定向控制台输出到StringBuilder
            var originalOutput = Console.Out;
            var stringBuilder = new StringBuilder();
            using (var stringWriter = new StringWriter(stringBuilder))
            {
                Console.SetOut(stringWriter);
                
                // 创建并运行数据验证演示
                var validationDemo = new DataValidationDemo();
                
                // 运行所有演示方法
                validationDemo.BasicValidationAttributesDemo();
                validationDemo.ValidationProcessDemo();
                validationDemo.CustomValidationAttributeDemo();
                validationDemo.ValidationErrorHandlingDemo();
                
                // 恢复原始输出
                Console.SetOut(originalOutput);
            }
            
            return Ok(new {
                DemoType = "数据验证和数据注解演示",
                Output = stringBuilder.ToString()
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new {
                Error = "演示过程中发生错误",
                Message = ex.Message
            });
        }
    }

    /// <summary>
    /// 获取Fluent验证演示结果
    /// </summary>
    /// <returns>Fluent验证演示的文本输出</returns>
    [HttpGet("fluent")]
    public IActionResult GetFluentValidationDemo()
    {
        try
        {
            // 重定向控制台输出到StringBuilder
            var originalOutput = Console.Out;
            var stringBuilder = new StringBuilder();
            using (var stringWriter = new StringWriter(stringBuilder))
            {
                Console.SetOut(stringWriter);
                
                // 创建并运行Fluent验证演示
                var fluentDemo = new FluentValidationDemo();
                
                // 运行所有演示方法
                fluentDemo.BasicSyntaxDemo();
                fluentDemo.CommonValidationRulesDemo();
                fluentDemo.CustomValidationRulesDemo();
                fluentDemo.MultiFieldValidationDemo();
                fluentDemo.ErrorMessageCustomizationDemo();
                
                // 恢复原始输出
                Console.SetOut(originalOutput);
            }
            
            return Ok(new {
                DemoType = "Fluent 验证框架演示",
                Output = stringBuilder.ToString()
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new {
                Error = "演示过程中发生错误",
                Message = ex.Message
            });
        }
    }
}