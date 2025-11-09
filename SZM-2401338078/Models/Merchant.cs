using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace SZM_2401338078.Models;

/// <summary>
/// 商户模型类 - 存储商户信息
/// </summary>
public class Merchant
{
    /// <summary>
    /// 商户ID
    /// </summary>
    [Key]
    public int Id { get; set; }
    
    /// <summary>
    /// 商户名称
    /// </summary>
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;
    
    /// <summary>
    /// 联系人姓名
    /// </summary>
    [Required]
    [StringLength(50)]
    public string ContactPerson { get; set; } = string.Empty;
    
    /// <summary>
    /// 联系电话
    /// </summary>
    [Required]
    [Phone]
    [StringLength(20)]
    public string PhoneNumber { get; set; } = string.Empty;
    
    /// <summary>
    /// 电子邮箱
    /// </summary>
    [EmailAddress]
    [StringLength(100)]
    public string Email { get; set; } = string.Empty;
    
    /// <summary>
    /// 商户地址
    /// </summary>
    [Required]
    [StringLength(255)]
    public string Address { get; set; } = string.Empty;
    
    /// <summary>
    /// 营业时间
    /// </summary>
    [StringLength(100)]
    public string BusinessHours { get; set; } = string.Empty;
    
    /// <summary>
    /// 商户状态
    /// </summary>
    [Required]
    [StringLength(20)]
    public string Status { get; set; } = "Active"; // Active, Inactive, Suspended
    
    /// <summary>
    /// 订单集合（一对多关系）
    /// </summary>
    public ICollection<Order> Orders { get; set; } = new List<Order>();
}