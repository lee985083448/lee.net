using FluentValidation;
using SZM_2401338078.Models;

namespace SZM_2401338078.FluentValidators
{
    public class OrderValidator : AbstractValidator<Order>
    {
        public OrderValidator()
        {
            // 订单号验证：非空、格式验证
            RuleFor(o => o.OrderNumber)
                .NotEmpty().WithMessage("订单号不能为空")
                .Matches(@"^ORD-\d{8}-\d{4}$").WithMessage("订单号格式错误（格式：ORD-日期-序号）");

            // 商户ID验证：非空且必须大于0
            RuleFor(o => o.MerchantId)
                .NotEmpty().WithMessage("商户ID不能为空")
                .GreaterThan(0).WithMessage("商户ID必须大于0");

            // 顾客姓名验证：非空、2-5个汉字
            RuleFor(o => o.CustomerName)
                .NotEmpty().WithMessage("顾客姓名不能为空")
                .Matches(@"^[\u4e00-\u9fa5]{2,5}$").WithMessage("顾客姓名需为2-5个汉字");

            // 联系电话验证：非空、有效的手机号格式
            RuleFor(o => o.CustomerPhone)
                .NotEmpty().WithMessage("联系电话不能为空")
                .Matches(@"^1[3-9]\d{9}$").WithMessage("手机号格式错误（11位数字）");

            // 用餐人数验证：必须在1-50之间
            RuleFor(o => o.GuestCount)
                .InclusiveBetween(1, 50).WithMessage("用餐人数必须在1-50之间");

            // 订单金额验证：必须大于0且最多保留2位小数
            RuleFor(o => o.Amount)
                .GreaterThan(0).WithMessage("订单金额必须大于0")
                .Must(amount => amount.ToString("F").Split('.')[1].Length <= 2)
                .WithMessage("订单金额最多保留2位小数");

            // 订单状态验证：非空且属于预设列表
            var validStatuses = new List<string> { "Pending", "Confirmed", "Completed", "Cancelled" };
            RuleFor(o => o.Status)
                .NotEmpty().WithMessage("订单状态不能为空")
                .Must(s => validStatuses.Contains(s)).WithMessage($"订单状态需为以下之一：{string.Join("、", validStatuses)}");
        }
    }
}