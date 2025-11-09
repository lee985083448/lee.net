using Microsoft.EntityFrameworkCore;
using SZM_2401338078.Models;

namespace SZM_2401338078.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {}

    public DbSet<User> Users { get; set; }
    public DbSet<Merchant> Merchants { get; set; }
    public DbSet<Order> Orders { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // 关闭自动命名约定，使用精确的列名映射
        modelBuilder.UsePropertyAccessMode(PropertyAccessMode.Property);

        // 配置用户实体 - 使用迁移文件中定义的表名
        modelBuilder.Entity<User>()
            .ToTable("Users");
            
        modelBuilder.Entity<User>()
            .HasIndex(u => u.WorkId)
            .IsUnique();
            
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();
        
        // 显式映射主键列名，与迁移文件保持一致
        modelBuilder.Entity<User>()
            .Property(u => u.Id)
            .HasColumnName("Id")
            .ValueGeneratedOnAdd(); // 设置自动增长
        
        // 映射所有其他列名，与迁移文件保持一致
        modelBuilder.Entity<User>()
            .Property(u => u.WorkId)
            .HasColumnName("WorkId");
            
        modelBuilder.Entity<User>()
            .Property(u => u.Name)
            .HasColumnName("Name");
            
        modelBuilder.Entity<User>()
            .Property(u => u.Email)
            .HasColumnName("Email");
            
        modelBuilder.Entity<User>()
            .Property(u => u.PasswordHash)
            .HasColumnName("PasswordHash");
            
        modelBuilder.Entity<User>()
            .Property(u => u.Role)
            .HasColumnName("Role");
        
        // 添加正确的列名映射，与迁移文件保持一致
        modelBuilder.Entity<User>()
            .Property(u => u.CreatedAt)
            .HasColumnName("CreatedAt")
            .HasDefaultValueSql("CURRENT_TIMESTAMP");
        
        modelBuilder.Entity<User>()
            .Property(u => u.UpdatedAt)
            .HasColumnName("UpdatedAt")
            .HasDefaultValueSql("CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP");
        
        // 配置商户实体
        modelBuilder.Entity<Merchant>()
            .HasIndex(m => m.Name);
        
        modelBuilder.Entity<Merchant>()
            .ToTable("merchant_info");
            
        // 显式映射主键列名，解决列名不匹配问题
        modelBuilder.Entity<Merchant>()
            .Property(m => m.Id)
            .HasColumnName("merchant_id")
            .ValueGeneratedOnAdd(); // 设置自动增长
            
        // 映射其他可能需要的列名
        modelBuilder.Entity<Merchant>()
            .Property(m => m.Name)
            .HasColumnName("merchant_name");
        
        modelBuilder.Entity<Merchant>()
            .Property(m => m.ContactPerson)
            .HasColumnName("contact_person");
        
        modelBuilder.Entity<Merchant>()
            .Property(m => m.PhoneNumber)
            .HasColumnName("phone_number");
        
        modelBuilder.Entity<Merchant>()
            .Property(m => m.Address)
            .HasColumnName("address");
        
        modelBuilder.Entity<Merchant>()
            .Property(m => m.Status)
            .HasColumnName("status");
        
        modelBuilder.Entity<Merchant>()
            .Property(m => m.Email)
            .HasColumnName("email");
            
        modelBuilder.Entity<Merchant>()
            .Property(m => m.BusinessHours)
            .HasColumnName("business_hours");
        
        // 配置订单实体
        modelBuilder.Entity<Order>()
            .HasIndex(o => o.OrderNumber)
            .IsUnique();
        
        modelBuilder.Entity<Order>()
            .ToTable("dining_info");
        
        modelBuilder.Entity<Order>()
            .Property(o => o.CreatedAt)
            .HasDefaultValueSql("CURRENT_TIMESTAMP");
        
        // 配置商户与订单的一对多关系
        modelBuilder.Entity<Merchant>()
            .HasMany(m => m.Orders)
            .WithOne(o => o.Merchant)
            .HasForeignKey(o => o.MerchantId)
            .OnDelete(DeleteBehavior.Cascade);
        
        // 添加复合索引以加速查询
        modelBuilder.Entity<Order>()
            .HasIndex(o => new { o.MerchantId, o.CreatedAt })
            .HasDatabaseName("IX_Order_Merchant_Time");
        
        // 配置Order的CustomerPhone索引
        modelBuilder.Entity<Order>()
            .HasIndex(o => o.CustomerPhone)
            .HasDatabaseName("IX_Order_Phone");
        
        // 配置Merchant的PhoneNumber唯一索引
        modelBuilder.Entity<Merchant>()
            .HasIndex(m => m.PhoneNumber)
            .IsUnique()
            .HasDatabaseName("IX_Merchant_Phone");
        
        // 配置Merchant的Email唯一索引
        modelBuilder.Entity<Merchant>()
            .HasIndex(m => m.Email)
            .IsUnique()
            .HasDatabaseName("IX_Merchant_Email")
            .HasFilter("[email] IS NOT NULL");
    }
}