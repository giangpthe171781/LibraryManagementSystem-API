using BusinessObject.Entities;

namespace WebAppAPI.Services
{
    public interface IJwtService
    {
        string GenerateToken(SystemAccount user);
        bool ValidateToken(string token);
        string? GetUserIdFromToken(string token);
        string? GetUserRoleFromToken(string token);
    }
}
