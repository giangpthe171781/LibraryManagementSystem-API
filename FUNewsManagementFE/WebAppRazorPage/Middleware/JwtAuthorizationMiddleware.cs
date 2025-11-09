using Microsoft.AspNetCore.Authorization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace WebAppRazorPage.Middleware
{
    public class JwtAuthorizationMiddleware
    {
        private readonly RequestDelegate _next;

        public JwtAuthorizationMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Check if the request is for a protected page
            var path = context.Request.Path.Value?.ToLower();
            
            // Skip authorization for public pages
            if (IsPublicPage(path))
            {
                await _next(context);
                return;
            }

            // Get JWT token from cookie or header
            var token = GetTokenFromRequest(context.Request);
            
            if (string.IsNullOrEmpty(token))
            {
                // Redirect to login if no token
                context.Response.Redirect("/SystemAccounts/Login");
                return;
            }

            try
            {
                // Validate and decode JWT token
                var handler = new JwtSecurityTokenHandler();
                var jsonToken = handler.ReadJwtToken(token);
                
                // Check if token is expired
                if (jsonToken.ValidTo <= DateTime.UtcNow)
                {
                    context.Response.Redirect("/SystemAccounts/Login");
                    return;
                }

                // Extract user claims from token
                var claims = jsonToken.Claims.ToList();
                var identity = new ClaimsIdentity(claims, "jwt");
                var principal = new ClaimsPrincipal(identity);
                
                // Set user context
                context.User = principal;

                // Check role-based authorization
                if (!IsAuthorizedForPath(path, principal))
                {
                    // Instead of blocking, redirect to appropriate page based on role
                    var userRole = principal.FindFirst(ClaimTypes.Role)?.Value;
                    var roleLevel = GetRoleLevel(userRole);
                    var redirectUrl = GetDefaultPageForRole(roleLevel);
                    
                    context.Response.Redirect(redirectUrl);
                    return;
                }
            }
            catch
            {
                // Invalid token
                context.Response.Redirect("/SystemAccounts/Login");
                return;
            }

            await _next(context);
        }

        private string? GetTokenFromRequest(HttpRequest request)
        {
            // Try to get token from cookie first
            if (request.Cookies.TryGetValue("jwt_token", out var cookieToken))
            {
                return cookieToken;
            }

            // Try to get token from Authorization header
            var authHeader = request.Headers["Authorization"].FirstOrDefault();
            if (authHeader != null && authHeader.StartsWith("Bearer "))
            {
                return authHeader.Substring("Bearer ".Length).Trim();
            }

            return null;
        }

        private bool IsPublicPage(string? path)
        {
            if (string.IsNullOrEmpty(path)) return true;

            var publicPaths = new[]
            {
                "/systemaccounts/login",
                "/error",
                "/",
                "/home",
                "/lib/",
                "/css/",
                "/js/",
                "/images/"
            };

            return publicPaths.Any(p => path.StartsWith(p));
        }

        private bool IsAuthorizedForPath(string? path, ClaimsPrincipal user)
        {
            if (string.IsNullOrEmpty(path)) return true;

            var userRole = user.FindFirst(ClaimTypes.Role)?.Value;
            if (string.IsNullOrEmpty(userRole)) return false;

            // Map string roles to numeric roles as per backend
            var roleMapping = new Dictionary<string, int>
            {
                ["Admin"] = 3,
                ["Staff"] = 2,
                ["Lecturer"] = 1
            };

            if (!roleMapping.ContainsKey(userRole))
                return false;

            var roleLevel = roleMapping[userRole];

            // Define role-based access rules based on backend controllers
            // Role 3 (Admin): Only SystemAccounts management and Reports
            if (roleLevel == 3)
            {
                var adminAllowedPaths = new[]
                {
                    "/systemaccounts/",
                    "/reports/"
                };
                return adminAllowedPaths.Any(allowedPath => path.StartsWith(allowedPath));
            }

            // Role 2 (Staff): Access to NewsArticles, Categories, Tags, EditProfile
            if (roleLevel == 2)
            {
                var staffAllowedPaths = new[]
                {
                    "/newsarticles/",
                    "/categories/",
                    "/tags/",
                    "/systemaccounts/editprofile"
                };
                return staffAllowedPaths.Any(allowedPath => path.StartsWith(allowedPath));
            }

            // Role 1 (Lecturer): Only access to LecturerNews and EditProfile
            if (roleLevel == 1)
            {
                var lecturerAllowedPaths = new[]
                {
                    "/newsarticles/lecturernews",
                    "/systemaccounts/editprofile"
                };
                return lecturerAllowedPaths.Any(allowedPath => path.StartsWith(allowedPath));
            }

            return false;
        }

        private int GetRoleLevel(string? userRole)
        {
            if (string.IsNullOrEmpty(userRole)) return 0;

            // Map string roles to numeric roles as per backend
            var roleMapping = new Dictionary<string, int>
            {
                ["Admin"] = 3,
                ["Staff"] = 2,
                ["Lecturer"] = 1
            };

            return roleMapping.ContainsKey(userRole) ? roleMapping[userRole] : 0;
        }

        private string GetDefaultPageForRole(int roleLevel)
        {
            return roleLevel switch
            {
                3 => "/SystemAccounts/Index",  // Admin
                2 => "/NewsArticles/Index",     // Staff
                1 => "/NewsArticles/LecturerNews", // Lecturer
                _ => "/SystemAccounts/Login"     // Default
            };
        }
    }

    // Extension method to register the middleware
    public static class JwtAuthorizationMiddlewareExtensions
    {
        public static IApplicationBuilder UseJwtAuthorization(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<JwtAuthorizationMiddleware>();
        }
    }
}
