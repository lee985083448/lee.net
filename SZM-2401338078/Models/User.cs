using System.ComponentModel.DataAnnotations;

namespace SZM_2401338078.Models;

/// <summary>
/// 用户模型类 - 存储用户信息
/// </summary>
public class User
{
    /// <summary>
    /// 用户ID
    /// </summary>
    [Key]
    public int Id { get; set; }
    
    /// <summary>
    /// 工号
    /// </summary>
    [Required]
    [StringLength(50)]
    public string WorkId { get; set; } = string.Empty;
    
    /// <summary>
    /// 用户姓名
    /// </summary>
    [Required]
    [StringLength(50)]
    public string Name { get; set; } = string.Empty;
    
    /// <summary>
    /// 邮箱地址
    /// </summary>
    [Required]
    [EmailAddress]
    [StringLength(100)]
    public string Email { get; set; } = string.Empty;
    
    /// <summary>
    /// 密码哈希值
    /// </summary>
    [Required]
    [StringLength(255)]
    public string PasswordHash { get; set; } = string.Empty;
    
    /// <summary>
    /// 用户角色
    /// </summary>
    [Required]
    [StringLength(20)]
    public string Role { get; set; } = string.Empty; // Admin, Teacher, Merchant, User
    
    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    /// <summary>
    /// 更新时间
    /// </summary>
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}