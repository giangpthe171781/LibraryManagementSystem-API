using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text.Json;

namespace WebAppRazorPage.Services
{
    public class JwtTokenService : IJwtTokenService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private const string TokenKey = "jwt_token";

        public JwtTokenService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public void StoreToken(string token)
        {
            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Lax,
                Expires = DateTime.UtcNow.AddHours(1)
            };
            
            _httpContextAccessor.HttpContext?.Response.Cookies.Append(TokenKey, token, cookieOptions);
        }

        public string? GetToken()
        {
            return _httpContextAccessor.HttpContext?.Request.Cookies[TokenKey];
        }

        public void RemoveToken()
        {
            _httpContextAccessor.HttpContext?.Response.Cookies.Delete(TokenKey);
        }

        public bool IsTokenValid()
        {
            var token = GetToken();
            if (string.IsNullOrEmpty(token))
                return false;

            try
            {
                var handler = new JwtSecurityTokenHandler();
                var jsonToken = handler.ReadJwtToken(token);
                
                return jsonToken.ValidTo > DateTime.UtcNow;
            }
            catch
            {
                return false;
            }
        }

        public ClaimsPrincipal? GetClaimsFromToken()
        {
            var token = GetToken();
            if (string.IsNullOrEmpty(token))
                return null;

            try
            {
                var handler = new JwtSecurityTokenHandler();
                var jsonToken = handler.ReadJwtToken(token);
                
                var claims = jsonToken.Claims.ToList();
                var identity = new ClaimsIdentity(claims, "jwt");
                return new ClaimsPrincipal(identity);
            }
            catch
            {
                return null;
            }
        }

        public string GetRoleFromToken()
        {
            var claims = GetClaimsFromToken();
            return claims?.FindFirst(ClaimTypes.Role)?.Value ?? "";
        }

        public string GetUserIdFromToken()
        {
            var claims = GetClaimsFromToken();
            return claims?.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "";
        }

        public string GetUserNameFromToken()
        {
            var claims = GetClaimsFromToken();
            return claims?.FindFirst(ClaimTypes.Name)?.Value ?? "";
        }

        public string GetUserEmailFromToken()
        {
            var claims = GetClaimsFromToken();
            return claims?.FindFirst(ClaimTypes.Email)?.Value ?? "";
        }
    }
}
