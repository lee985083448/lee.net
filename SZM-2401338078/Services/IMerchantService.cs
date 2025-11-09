using SZM_2401338078.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SZM_2401338078.Services;

public interface IMerchantService
{
    Task<IEnumerable<Merchant>> GetAllMerchantsAsync();
    Task<Merchant> GetMerchantByIdAsync(int id);
    Task<Merchant> AddMerchantAsync(Merchant merchant);
    Task<Merchant> UpdateMerchantAsync(Merchant merchant);
    Task<bool> DeleteMerchantAsync(int id);
    Task<IEnumerable<Merchant>> SearchMerchantsByNameAsync(string name);
}