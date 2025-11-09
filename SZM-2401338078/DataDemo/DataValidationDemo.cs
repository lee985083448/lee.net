using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace SZM_2401338078.DataDemo
{
    /// <summary>
    /// 数据验证和数据注解演示类
    /// 展示.NET中的数据验证功能和数据注解的使用
    /// </summary>
    public class DataValidationDemo
    {
        /// <summary>
        /// 演示常用的数据验证注解
        /// </summary>
        public void BasicValidationAttributesDemo()
        {
            Console.WriteLine("=== 常用数据验证注解演示 ===");
            
            Console.WriteLine("1. Required - 必填字段验证:");
            Console.WriteLine("// [Required(ErrorMessage = \"此字段为必填项\")]");
            
            Console.WriteLine("\n2. StringLength - 字符串长度验证:");
            Console.WriteLine("// [StringLength(50, MinimumLength = 2, ErrorMessage = \"长度必须在2到50个字符之间\")]");
            
            Console.WriteLine("\n3. Range - 数值范围验证:");
            Console.WriteLine("// [Range(18, 100, ErrorMessage = \"年龄必须在18到100之间\")]");
            
            Console.WriteLine("\n4. EmailAddress - 邮箱格式验证:");
            Console.WriteLine("// [EmailAddress(ErrorMessage = \"请输入有效的邮箱地址\")]");
            
            Console.WriteLine("\n5. RegularExpression - 正则表达式验证:");
            Console.WriteLine("// [RegularExpression(@\"^\\d{10,20}$\", ErrorMessage = \"电话号码格式不正确\")]");
            
            Console.WriteLine("\n6. DataType - 数据类型指定:");
            Console.WriteLine("// [DataType(DataType.PhoneNumber)]");
            Console.WriteLine("// [DataType(DataType.Date)]");
        }

        /// <summary>
        /// 演示验证上下文类和验证过程
        /// </summary>
        public void ValidationProcessDemo()
        {
            Console.WriteLine("\n=== 数据验证过程演示 ===");
            
            // 创建测试对象
            var invalidProduct = new Product
            {
                Name = "", // 空名称 - 验证失败
                Price = -10m, // 负价格 - 验证失败
                StockQuantity = 10000 // 超出库存限制 - 验证失败
            };
            
            var validProduct = new Product
            {
                Name = "测试产品",
                Price = 99.99m,
                StockQuantity = 100
            };
            
            // 验证无效对象
            Console.WriteLine("1. 验证无效对象:");
            var invalidResults = ValidateModel(invalidProduct);
            foreach (var error in invalidResults)
            {
                Console.WriteLine($"- 错误: {error.ErrorMessage}");
            }
            
            // 验证有效对象
            Console.WriteLine("\n2. 验证有效对象:");
            var validResults = ValidateModel(validProduct);
            if (validResults.Any())
            {
                foreach (var error in validResults)
                {
                    Console.WriteLine($"- 错误: {error.ErrorMessage}");
                }
            }
            else
            {
                Console.WriteLine("验证通过，对象有效!");
            }
        }

        /// <summary>
        /// 验证模型对象
        /// </summary>
        private IList<ValidationResult> ValidateModel(object model)
        {
            var validationResults = new List<ValidationResult>();
            var validationContext = new ValidationContext(model, null, null);
            Validator.TryValidateObject(model, validationContext, validationResults, true);
            return validationResults;
        }

        /// <summary>
        /// 演示自定义数据验证注解的创建和使用
        /// </summary>
        public void CustomValidationAttributeDemo()
        {
            Console.WriteLine("\n=== 自定义数据验证注解演示 ===");
            
            // 测试自定义验证器
            var invalidOrder = new OrderInfo
            {
                OrderNumber = "ORD-123", // 格式正确
                TotalAmount = 500m, // 低于最小金额要求
                CustomerEmail = "invalid-email"
            };
            
            var validOrder = new OrderInfo
            {
                OrderNumber = "ORD-123456", // 格式正确
                TotalAmount = 1000m, // 满足最小金额要求
                CustomerEmail = "customer@example.com"
            };
            
            Console.WriteLine("1. 验证无效订单:");
            var invalidOrderResults = ValidateModel(invalidOrder);
            foreach (var error in invalidOrderResults)
            {
                Console.WriteLine($"- 错误: {error.ErrorMessage}");
            }
            
            Console.WriteLine("\n2. 验证有效订单:");
            var validOrderResults = ValidateModel(validOrder);
            if (validOrderResults.Any())
            {
                foreach (var error in validOrderResults)
                {
                    Console.WriteLine($"- 错误: {error.ErrorMessage}");
                }
            }
            else
            {
                Console.WriteLine("验证通过，订单信息有效!");
            }
        }

        /// <summary>
        /// 演示数据验证错误信息的处理技巧
        /// </summary>
        public void ValidationErrorHandlingDemo()
        {
            Console.WriteLine("\n=== 数据验证错误信息处理演示 ===");
            
            Console.WriteLine("1. 错误消息国际化:");
            Console.WriteLine("// 使用资源文件存储错误消息");
            Console.WriteLine("// [Required(ErrorMessageResourceName = \"RequiredField\", ErrorMessageResourceType = typeof(Resources))]");
            
            Console.WriteLine("\n2. 错误消息格式化:");
            Console.WriteLine("// [StringLength(50, ErrorMessage = \"{0}长度不能超过{1}个字符\", MinimumLength = 2)]");
            
            Console.WriteLine("\n3. 错误聚合和展示:");
            Console.WriteLine("// 示例: 将验证错误转换为友好的错误消息集合");
            
            var product = new Product { Name = "", Price = -5m };
            var errors = ValidateModel(product);
            
            Console.WriteLine("\n错误聚合示例:");
            var errorDictionary = errors
                .GroupBy(e => e.MemberNames.FirstOrDefault() ?? "General")
                .ToDictionary(
                    g => g.Key,
                    g => string.Join(", ", g.Select(e => e.ErrorMessage))
                );
            
            foreach (var kvp in errorDictionary)
            {
                Console.WriteLine($"字段 '{kvp.Key}': {kvp.Value}");
            }
        }

        /// <summary>
        /// 产品模型类 - 用于演示数据验证
        /// </summary>
        public class Product
        {
            public Product()
            {
                Name = string.Empty;
                Price = 0.01m;
            }
            
            [Required(ErrorMessage = "产品名称不能为空")]
            [StringLength(100, MinimumLength = 2, ErrorMessage = "产品名称长度必须在2到100个字符之间")]
            public string Name { get; set; }

            [Required(ErrorMessage = "产品价格不能为空")]
            [Range(typeof(decimal), "0.01", "999999.99", ErrorMessage = "产品价格必须在0.01到999999.99之间")]
            public decimal Price { get; set; }

            [Range(0, 9999, ErrorMessage = "库存数量不能超过9999")]
            public int StockQuantity { get; set; }

            [DataType(DataType.Date)]
            public DateTime? ExpiryDate { get; set; }
        }

        /// <summary>
        /// 订单信息类 - 用于演示自定义验证器
        /// </summary>
        public class OrderInfo
        {
            public OrderInfo()
            {
                OrderNumber = string.Empty;
                TotalAmount = 1000.0m;
                CustomerEmail = string.Empty;
            }
            
            [Required(ErrorMessage = "订单号不能为空")]
            [RegularExpression(@"^ORD-\d{6}$", ErrorMessage = "订单号格式必须为ORD-XXXXXX")]
            public string OrderNumber { get; set; }

            [Required]
            [Range(typeof(decimal), "1000.0", "999999.99", ErrorMessage = "订单总金额必须大于1000")]
            public decimal TotalAmount { get; set; }

            [Required]
            [EmailAddress(ErrorMessage = "请输入有效的邮箱地址")]
            public string CustomerEmail { get; set; }
        }


    }
}