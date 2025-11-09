using SZM_2401338078.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SZM_2401338078.Services;

public interface IUserService
{
    Task<IEnumerable<User>> GetAllUsersAsync();
    Task<User> GetUserByIdAsync(int id);
    Task<User> AddUserAsync(User user);
    Task<User> UpdateUserAsync(User user);
    Task<bool> DeleteUserAsync(int id);
    Task<User> LoginAsync(string workId, string password);
}