using System.ComponentModel.DataAnnotations;

namespace SZM_2401338078.Models;

/// <summary>
/// 订单模型类 - 存储订单信息
/// </summary>
public class Order
{
    /// <summary>
    /// 订单ID
    /// </summary>
    [Key]
    public int Id { get; set; }
    
    /// <summary>
    /// 订单号
    /// </summary>
    [Required]
    [StringLength(50)]
    public string OrderNumber { get; set; } = string.Empty;
    
    /// <summary>
    /// 商户ID（外键）
    /// </summary>
    [Required]
    public int MerchantId { get; set; }
    
    /// <summary>
    /// 商户（导航属性）
    /// </summary>
    public Merchant Merchant { get; set; } = null!; // 使用null!表示运行时不会为null
    
    /// <summary>
    /// 下单人姓名
    /// </summary>
    [Required]
    [StringLength(50)]
    public string CustomerName { get; set; } = string.Empty;
    
    /// <summary>
    /// 联系电话
    /// </summary>
    [Required]
    [Phone]
    [StringLength(20)]
    public string CustomerPhone { get; set; } = string.Empty;
    
    /// <summary>
    /// 用餐人数
    /// </summary>
    [Range(1, 50)]
    public int GuestCount { get; set; } = 1;
    
    /// <summary>
    /// 订单金额
    /// </summary>
    [Required]
    [Range(0, double.MaxValue)]
    public decimal Amount { get; set; }
    
    /// <summary>
    /// 订单状态
    /// </summary>
    [Required]
    [StringLength(20)]
    public string Status { get; set; } = "Pending"; // Pending, Confirmed, Completed, Cancelled
    
    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    
    /// <summary>
    /// 支付时间
    /// </summary>
    public DateTime? PaidAt { get; set; }
    
    /// <summary>
    /// 完成时间
    /// </summary>
    public DateTime? CompletedAt { get; set; }
}