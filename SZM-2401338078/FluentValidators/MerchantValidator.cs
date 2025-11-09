using FluentValidation;
using SZM_2401338078.Models;

namespace SZM_2401338078.FluentValidators
{
    public class MerchantValidator : AbstractValidator<Merchant>
    {
        public MerchantValidator()
        {
            // 商户名称验证：非空且长度限制
            RuleFor(m => m.Name)
                .NotEmpty().WithMessage("商户名称不能为空")
                .Length(2, 100).WithMessage("商户名称长度必须在2-100个字符之间");

            // 联系人姓名验证：非空、2-5个汉字
            RuleFor(m => m.ContactPerson)
                .NotEmpty().WithMessage("联系人姓名不能为空")
                .Matches(@"^[\u4e00-\u9fa5]{2,5}$").WithMessage("联系人姓名需为2-5个汉字");

            // 联系电话验证：非空、有效的手机号格式
            RuleFor(m => m.PhoneNumber)
                .NotEmpty().WithMessage("联系电话不能为空")
                .Matches(@"^1[3-9]\d{9}$").WithMessage("手机号格式错误（11位数字）");

            // 邮箱验证：可选，但如果提供则必须是有效的邮箱格式
            RuleFor(m => m.Email)
                .EmailAddress().WithMessage("邮箱格式错误")
                .When(m => !string.IsNullOrEmpty(m.Email));

            // 商户地址验证：非空且长度限制
            RuleFor(m => m.Address)
                .NotEmpty().WithMessage("商户地址不能为空")
                .Length(5, 255).WithMessage("商户地址长度必须在5-255个字符之间");

            // 商户状态验证：非空且属于预设列表
            var validStatuses = new List<string> { "Active", "Inactive", "Suspended" };
            RuleFor(m => m.Status)
                .NotEmpty().WithMessage("商户状态不能为空")
                .Must(s => validStatuses.Contains(s)).WithMessage($"商户状态需为以下之一：{string.Join("、", validStatuses)}");
        }
    }
}