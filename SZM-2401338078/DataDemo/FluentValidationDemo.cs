using System;
using System.Collections.Generic;
using System.Linq;

namespace SZM_2401338078.DataDemo
{
    /// <summary>
    /// Fluent验证框架演示类
    /// 展示Fluent验证的基本语法、常用验证规则和自定义验证器
    /// </summary>
    public class FluentValidationDemo
    {
        /// <summary>
        /// 演示Fluent验证框架的基本语法和用法
        /// </summary>
        public void BasicSyntaxDemo()
        {
            Console.WriteLine("=== Fluent验证框架基本语法演示 ===");
            
            Console.WriteLine("Fluent验证框架的基本结构:");
            Console.WriteLine("// public class UserValidator : AbstractValidator<User>");
            Console.WriteLine("// {");
            Console.WriteLine("//     public UserValidator()");
            Console.WriteLine("//     {");
            Console.WriteLine("//         RuleFor(user => user.Name).NotEmpty().Length(2, 50);");
            Console.WriteLine("//         RuleFor(user => user.Age).InclusiveBetween(18, 100);");
            Console.WriteLine("//         RuleFor(user => user.Email).EmailAddress();");
            Console.WriteLine("//     }");
            Console.WriteLine("// }");
            
            Console.WriteLine("\n使用验证器:");
            Console.WriteLine("// var validator = new UserValidator();");
            Console.WriteLine("// var validationResult = validator.Validate(user);");
            Console.WriteLine("// if (!validationResult.IsValid)");
            Console.WriteLine("// {");
            Console.WriteLine("//     foreach (var error in validationResult.Errors)");
            Console.WriteLine("//     {");
            Console.WriteLine("//         Console.WriteLine(error.ErrorMessage);");
            Console.WriteLine("//     }");
            Console.WriteLine("// }");
        }

        /// <summary>
        /// 演示常用的验证规则和验证器
        /// </summary>
        public void CommonValidationRulesDemo()
        {
            Console.WriteLine("\n=== 常用验证规则演示 ===");
            
            Console.WriteLine("1. 必填字段验证 (NotEmpty):");
            Console.WriteLine("// RuleFor(x => x.Name).NotEmpty().WithMessage(\"名称不能为空\");");
            
            Console.WriteLine("\n2. 字符串长度验证 (Length/MaximumLength/MinimumLength):");
            Console.WriteLine("// RuleFor(x => x.Description).Length(10, 200);");
            Console.WriteLine("// RuleFor(x => x.Title).MaximumLength(100);");
            Console.WriteLine("// RuleFor(x => x.Code).MinimumLength(3);");
            
            Console.WriteLine("\n3. 数值范围验证 (InclusiveBetween/ExclusiveBetween):");
            Console.WriteLine("// RuleFor(x => x.Price).InclusiveBetween(0.01, 9999.99);");
            Console.WriteLine("// RuleFor(x => x.Quantity).ExclusiveBetween(0, 1000);");
            
            Console.WriteLine("\n4. 正则表达式验证 (Matches):");
            Console.WriteLine("// RuleFor(x => x.PhoneNumber).Matches(@\"^\\d{10,11}$\");");
            
            Console.WriteLine("\n5. 邮箱格式验证 (EmailAddress):");
            Console.WriteLine("// RuleFor(x => x.Email).EmailAddress(FluentValidation.Validators.EmailValidationMode.Net4xRegex);");
            
            Console.WriteLine("\n6. 比较验证 (Equal/NotEqual/GreaterThan/LessThan):");
            Console.WriteLine("// RuleFor(x => x.PasswordConfirmation).Equal(x => x.Password);");
            Console.WriteLine("// RuleFor(x => x.EndDate).GreaterThan(x => x.StartDate);");
            
            Console.WriteLine("\n7. 集合验证 (Must):");
            Console.WriteLine("// RuleFor(x => x.Items).Must(items => items.Count <= 10);");
        }

        /// <summary>
        /// 演示自定义验证规则和验证器的应用
        /// </summary>
        public void CustomValidationRulesDemo()
        {
            Console.WriteLine("\n=== 自定义验证规则演示 ===");
            
            Console.WriteLine("1. 使用Must方法创建自定义验证:");
            Console.WriteLine("// RuleFor(x => x.Username)");
            Console.WriteLine("//     .Must(username => !username.Contains(\"admin\"))");
            Console.WriteLine("//     .WithMessage(\"用户名不能包含'admin'\");");
            
            Console.WriteLine("\n2. 创建自定义验证器类:");
            Console.WriteLine("// public class StrongPasswordValidator : PropertyValidator");
            Console.WriteLine("// {");
            Console.WriteLine("//     public override string Name => \"StrongPassword\");");
            
            Console.WriteLine("\n3. 使用依赖注入的服务进行验证:");
            Console.WriteLine("// RuleFor(x => x.Email)");
            Console.WriteLine("//     .MustAsync(async (email, cancellation) => !await _userService.EmailExistsAsync(email));");
            
            // 演示自定义验证逻辑
            var customerValidator = new CustomerValidator();
            
            var invalidCustomer = new Customer
            {
                Name = "A", // 太短
                Email = "invalid-email",
                Age = 15, // 未成年
                PhoneNumber = "123"
            };
            
            var validCustomer = new Customer
            {
                Name = "张三",
                Email = "zhangsan@example.com",
                Age = 25,
                PhoneNumber = "13800138000"
            };
            
            Console.WriteLine("\n自定义验证器测试:");
            Console.WriteLine("无效客户信息:");
            var invalidResults = ValidateCustomer(invalidCustomer);
            foreach (var error in invalidResults)
            {
                Console.WriteLine($"- {error}");
            }
            
            Console.WriteLine("\n有效客户信息:");
            var validResults = ValidateCustomer(validCustomer);
            if (validResults.Any())
            {
                foreach (var error in validResults)
                {
                    Console.WriteLine($"- {error}");
                }
            }
            else
            {
                Console.WriteLine("验证通过!");
            }
        }

        /// <summary>
        /// 演示处理多个字段之间的验证关系
        /// </summary>
        public void MultiFieldValidationDemo()
        {
            Console.WriteLine("\n=== 多字段关系验证演示 ===");
            
            Console.WriteLine("1. 字段间比较:");
            Console.WriteLine("// RuleFor(x => x.EndDate).GreaterThan(x => x.StartDate);");
            
            Console.WriteLine("\n2. 条件验证 (When):");
            Console.WriteLine("// RuleFor(x => x.PaymentDetails)");
            Console.WriteLine("//     .NotEmpty()");
            Console.WriteLine("//     .When(x => x.OrderType == OrderType.Paid);");
            
            Console.WriteLine("\n3. 条件验证 (Unless):");
            Console.WriteLine("// RuleFor(x => x.GuestName)");
            Console.WriteLine("//     .NotEmpty()");
            Console.WriteLine("//     .Unless(x => x.IsMember);");
            
            Console.WriteLine("\n4. 跨字段自定义验证:");
            Console.WriteLine("// RuleFor(x => x)");
            Console.WriteLine("//     .Must(instance => instance.TotalPrice > instance.Discount)");
            Console.WriteLine("//     .WithMessage(\"总价必须大于折扣\");");
            
            // 测试复杂对象验证
            var bookingValidator = new BookingValidator();
            
            var invalidBooking = new Booking
            {
                StartDate = DateTime.Now.AddDays(5),
                EndDate = DateTime.Now.AddDays(3), // 结束日期早于开始日期
                NumberOfGuests = 15, // 超过最大容量
                IsSpecialRate = true,
                SpecialRateReason = ""
            };
            
            var validBooking = new Booking
            {
                StartDate = DateTime.Now.AddDays(1),
                EndDate = DateTime.Now.AddDays(3),
                NumberOfGuests = 8,
                IsSpecialRate = true,
                SpecialRateReason = "公司团建"
            };
            
            Console.WriteLine("\n复杂预订验证测试:");
            Console.WriteLine("无效预订:");
            var invalidBookingResults = ValidateBooking(invalidBooking);
            foreach (var error in invalidBookingResults)
            {
                Console.WriteLine($"- {error}");
            }
            
            Console.WriteLine("\n有效预订:");
            var validBookingResults = ValidateBooking(validBooking);
            if (validBookingResults.Any())
            {
                foreach (var error in validBookingResults)
                {
                    Console.WriteLine($"- {error}");
                }
            }
            else
            {
                Console.WriteLine("验证通过!");
            }
        }

        /// <summary>
        /// 演示错误消息的自定义和本地化
        /// </summary>
        public void ErrorMessageCustomizationDemo()
        {
            Console.WriteLine("\n=== 错误消息自定义演示 ===");
            
            Console.WriteLine("1. 基本错误消息:");
            Console.WriteLine("// RuleFor(x => x.Name).NotEmpty().WithMessage(\"名称不能为空\");");
            
            Console.WriteLine("\n2. 动态错误消息:");
            Console.WriteLine("// RuleFor(x => x.Age)");
            Console.WriteLine("//     .GreaterThan(18)");
            Console.WriteLine("//     .WithMessage(\"年龄必须大于 {{ComparisonValue}}，当前值: {{PropertyValue}}\");");
            
            Console.WriteLine("\n3. 错误消息国际化:");
            Console.WriteLine("// RuleFor(x => x.Email)");
            Console.WriteLine("//     .EmailAddress()");
            Console.WriteLine("//     .WithMessage(localizer[\"InvalidEmail\"]);");
            
            Console.WriteLine("\n4. 错误代码:");
            Console.WriteLine("// RuleFor(x => x.Password)");
            Console.WriteLine("//     .MinimumLength(8)");
            Console.WriteLine("//     .WithMessage(\"密码太短\").WithErrorCode(\"PW001\");");
        }

        // 模拟验证方法
        private List<string> ValidateCustomer(Customer customer)
        {
            var errors = new List<string>();
            
            // 名称验证
            if (string.IsNullOrWhiteSpace(customer.Name) || customer.Name.Length < 2)
            {
                errors.Add("客户名称不能为空且长度至少为2个字符");
            }
            
            // 邮箱验证
            if (!customer.Email.Contains("@") || !customer.Email.Contains("."))
            {
                errors.Add("请输入有效的邮箱地址");
            }
            
            // 年龄验证
            if (customer.Age < 18)
            {
                errors.Add("客户必须年满18岁");
            }
            
            // 电话号码验证
            if (customer.PhoneNumber.Length < 10)
            {
                errors.Add("电话号码长度不正确");
            }
            
            return errors;
        }

        private List<string> ValidateBooking(Booking booking)
        {
            var errors = new List<string>();
            
            // 日期验证
            if (booking.EndDate <= booking.StartDate)
            {
                errors.Add("结束日期必须晚于开始日期");
            }
            
            // 客人数量验证
            if (booking.NumberOfGuests > 10)
            {
                errors.Add("客人数量不能超过10人");
            }
            
            // 特殊价格验证
            if (booking.IsSpecialRate && string.IsNullOrWhiteSpace(booking.SpecialRateReason))
            {
                errors.Add("选择特殊价格时必须提供原因");
            }
            
            return errors;
        }
    }

    // 演示用模型类
    public class Customer
    {
        public Customer()
        {
            Name = string.Empty;
            Email = string.Empty;
            PhoneNumber = string.Empty;
        }
        
        public string Name { get; set; }
        public string Email { get; set; }
        public int Age { get; set; }
        public string PhoneNumber { get; set; }
    }

    public class Booking
    {
        public Booking()
        {
            StartDate = DateTime.Now;
            EndDate = DateTime.Now.AddDays(1);
            SpecialRateReason = string.Empty;
        }
        
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int NumberOfGuests { get; set; }
        public bool IsSpecialRate { get; set; }
        public string SpecialRateReason { get; set; }
    }

    // 模拟验证器类
    public class CustomerValidator
    {
        // 模拟验证逻辑
    }

    public class BookingValidator
    {
        // 模拟验证逻辑
    }
}