using FluentValidation;
using SZM_2401338078.Models;

namespace SZM_2401338078.FluentValidators
{
    public class UserValidator : AbstractValidator<User>
    {
        public UserValidator()
        {
            // 工号验证：非空、以"T"开头、符合格式要求
            RuleFor(u => u.WorkId)
                .NotEmpty().WithMessage("教职工工号不能为空")
                .Length(10).WithMessage("工号必须为10位")
                .Matches(@"^T\d{9}$").WithMessage("工号格式错误（需以T开头，后跟9位数字）");

            // 姓名验证：非空、2-5个汉字
            RuleFor(u => u.Name)
                .NotEmpty().WithMessage("姓名不能为空")
                .Matches(@"^[\u4e00-\u9fa5]{2,5}$").WithMessage("姓名需为2-5个汉字");

            // 邮箱验证：非空、有效的邮箱格式
            RuleFor(u => u.Email)
                .NotEmpty().WithMessage("邮箱地址不能为空")
                .EmailAddress().WithMessage("邮箱格式错误");

            // 密码验证：非空且长度≥32位（加密后长度）
            RuleFor(u => u.PasswordHash)
                .NotEmpty().WithMessage("密码不能为空")
                .Length(32, 255).WithMessage("密码加密后长度必须在32-255位之间");

            // 角色验证：非空且属于预设列表
            var validRoles = new List<string> { "Admin", "Teacher", "Merchant", "User" };
            RuleFor(u => u.Role)
                .NotEmpty().WithMessage("用户角色不能为空")
                .Must(r => validRoles.Contains(r)).WithMessage($"角色需为以下之一：{string.Join("、", validRoles)}");
        }
    }
}