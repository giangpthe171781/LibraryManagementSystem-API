using System.Security.Claims;

namespace WebAppRazorPage.Services
{
    public interface IJwtTokenService
    {
        void StoreToken(string token);
        string? GetToken();
        void RemoveToken();
        bool IsTokenValid();
        ClaimsPrincipal? GetClaimsFromToken();
        string GetRoleFromToken();
        string GetUserIdFromToken();
        string GetUserNameFromToken();
        string GetUserEmailFromToken();
    }
}
