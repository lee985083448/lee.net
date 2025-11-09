using SZM_2401338078.Data;
using SZM_2401338078.Models;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace SZM_2401338078.Services
{
    public class MerchantService : IMerchantService
    {
        private readonly AppDbContext _dbContext;

        public MerchantService(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<SZM_2401338078.Models.Merchant>> GetAllMerchantsAsync()
        {
            return await _dbContext.Merchants.ToListAsync();
        }

        public async Task<SZM_2401338078.Models.Merchant> GetMerchantByIdAsync(int id)
            {
                return await _dbContext.Merchants.FindAsync(id) ?? throw new KeyNotFoundException($"Merchant with id {id} not found");
            }

        public async Task<SZM_2401338078.Models.Merchant> AddMerchantAsync(SZM_2401338078.Models.Merchant merchant)
        {
            _dbContext.Merchants.Add(merchant);
            await _dbContext.SaveChangesAsync();
            return merchant;
        }

        public async Task<SZM_2401338078.Models.Merchant> UpdateMerchantAsync(SZM_2401338078.Models.Merchant merchant)
        {
            _dbContext.Entry(merchant).State = EntityState.Modified;
            await _dbContext.SaveChangesAsync();
            return merchant;
        }

        public async Task<bool> DeleteMerchantAsync(int id)
        {
            var merchant = await _dbContext.Merchants.FindAsync(id);
            if (merchant == null)
            {
                return false;
            }
            _dbContext.Merchants.Remove(merchant);
            await _dbContext.SaveChangesAsync();
            return true;
        }

        // 搜索商户
        public async Task<IEnumerable<SZM_2401338078.Models.Merchant>> SearchMerchantsByNameAsync(string name)
        {
            return await _dbContext.Merchants
                .Where(m => m.Name.Contains(name))
                .ToListAsync();
        }

        // 获取商户流水（暂时返回模拟数据）
        public (IEnumerable<object>, int) GetMerchantFlows(int merchantId, DateTime startDate, DateTime endDate, int pageIndex, int pageSize)
        {
            // 模拟数据，实际应用中应从数据库查询
            var mockFlows = new List<object>
            {
                new { Id = 1, Amount = 100.0, Type = "收入", CreateTime = DateTime.Now.AddDays(-1) },
                new { Id = 2, Amount = 50.0, Type = "支出", CreateTime = DateTime.Now.AddDays(-2) }
            };
            
            return (mockFlows, mockFlows.Count);
        }

        // 导出流水为Excel（暂时返回空字节数组）
        public byte[] ExportFlowsToExcel(IEnumerable<object> flows)
        {
            // 实际应用中应使用EPPlus生成Excel
            return new byte[0];
        }
    }
}