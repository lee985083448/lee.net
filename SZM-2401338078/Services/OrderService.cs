using Microsoft.EntityFrameworkCore;
using SZM_2401338078.Data;
using SZM_2401338078.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace SZM_2401338078.Services;

public class OrderService : IOrderService
{
    private readonly AppDbContext _context;

    public OrderService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<SZM_2401338078.Models.Order>> GetAllOrdersAsync()
    {
        return await _context.Orders.ToListAsync();
    }

    public async Task<SZM_2401338078.Models.Order> GetOrderByIdAsync(int id)
    {
        return await _context.Orders.FindAsync(id) ?? throw new KeyNotFoundException($"Order with id {id} not found");
    }

    public async Task<SZM_2401338078.Models.Order> AddOrderAsync(SZM_2401338078.Models.Order order)
    {
        _context.Orders.Add(order);
        await _context.SaveChangesAsync();
        return order;
    }

    public async Task<bool> UpdateOrderStatusAsync(int id, string status)
    {
        var order = await _context.Orders.FindAsync(id);
        if (order == null)
        {
            return false;
        }
        order.Status = status;
        
        // 根据状态更新相应的时间
        if (status == "Paid")
        {
            order.PaidAt = DateTime.Now;
        }
        else if (status == "Completed")
        {
            order.CompletedAt = DateTime.Now;
        }
        
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<SZM_2401338078.Models.Order>> GetOrdersByMerchantIdAsync(int merchantId)
    {
        return await _context.Orders
            .Where(o => o.MerchantId == merchantId)
            .ToListAsync();
    }

    public async Task<IEnumerable<SZM_2401338078.Models.Order>> GetTodayOrdersAsync()
    {
        var today = DateTime.Today;
        return await _context.Orders
            .Where(o => o.CreatedAt.Date == today)
            .ToListAsync();
    }
}