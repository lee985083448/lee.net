using SZM_2401338078.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SZM_2401338078.Services;

public interface IOrderService
{
    Task<IEnumerable<Order>> GetAllOrdersAsync();
    Task<Order> GetOrderByIdAsync(int id);
    Task<Order> AddOrderAsync(Order order);
    Task<bool> UpdateOrderStatusAsync(int id, string status);
    Task<IEnumerable<Order>> GetOrdersByMerchantIdAsync(int merchantId);
    Task<IEnumerable<Order>> GetTodayOrdersAsync();
}