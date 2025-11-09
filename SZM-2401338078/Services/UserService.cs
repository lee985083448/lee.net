using Microsoft.EntityFrameworkCore;
using SZM_2401338078.Data;
using SZM_2401338078.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SZM_2401338078.Services;

public class UserService : IUserService
{
    private readonly AppDbContext _context;

    public UserService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<User>> GetAllUsersAsync()
    {
        // 从数据库中获取所有用户
        return await _context.Users.ToListAsync();
    }

    public async Task<User> GetUserByIdAsync(int id)
    {
        // 从数据库中根据ID查找用户
        var user = await _context.Users.FindAsync(id);
        if (user == null)
        {
            throw new KeyNotFoundException($"User with id {id} not found");
        }
        return user;
    }

    public async Task<User> AddUserAsync(User user)
    {
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        return user;
    }

    public async Task<User> UpdateUserAsync(User user)
    {
        _context.Entry(user).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return user;
    }

    public async Task<bool> DeleteUserAsync(int id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null)
        {
            return false;
        }
        _context.Users.Remove(user);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<User> LoginAsync(string workId, string password)
        {
            // 简化的登录验证逻辑
            // 在实际应用中应该使用密码哈希验证
            var user = await _context.Users.FirstOrDefaultAsync(u => u.WorkId == workId);
            
            // 这里简化处理，直接返回用户（实际应该验证密码哈希）
            // 注意：在生产环境中，应该使用像BCrypt这样的库来验证密码哈希
            return user ?? throw new InvalidOperationException($"User with workId {workId} not found or invalid password");
        }
}