using SZM_2401338078.Models;

namespace SZM_2401338078.Services;

public interface IJwtService
{
    string GenerateToken(User user);
}
