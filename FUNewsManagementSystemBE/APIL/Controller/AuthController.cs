using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace WebAppAPI.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        [HttpGet("test")]
        [Authorize]
        public IActionResult TestAuth()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var userName = User.FindFirst(ClaimTypes.Name)?.Value;
            var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
            var userEmail = User.FindFirst(ClaimTypes.Email)?.Value;

            return Ok(new
            {
                message = "JWT Authentication hoạt động thành công!",
                user = new
                {
                    id = userId,
                    name = userName,
                    email = userEmail,
                    role = userRole
                },
                timestamp = DateTime.UtcNow
            });
        }

        [HttpGet("admin-only")]
        [Authorize(Roles = "Admin")] // Chỉ Admin
        public IActionResult AdminOnly()
        {
            return Ok(new
            {
                message = "Chỉ Admin mới có thể truy cập endpoint này!",
                timestamp = DateTime.UtcNow
            });
        }

        [HttpGet("staff-only")]
        [Authorize(Roles = "Staff")] // Admin và Staff
        public IActionResult StaffOnly()
        {
            return Ok(new
            {
                message = "Admin và Staff có thể truy cập endpoint này!",
                timestamp = DateTime.UtcNow
            });
        }

        [HttpGet("lecturer-only")]
        [Authorize(Roles = "Lecturer")] // Chỉ Lecturer
        public IActionResult LecturerOnly()
        {
            return Ok(new
            {
                message = "Chỉ Lecturer mới có thể truy cập endpoint này!",
                timestamp = DateTime.UtcNow
            });
        }

        [HttpGet("public")]
        [AllowAnonymous]
        public IActionResult PublicEndpoint()
        {
            return Ok(new
            {
                message = "Endpoint công khai - không cần đăng nhập!",
                timestamp = DateTime.UtcNow
            });
        }
    }
}
