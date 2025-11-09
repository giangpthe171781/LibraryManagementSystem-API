using BusinessObject.Entities;
using BusinessObject.Model;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using WebAppAPI.Services;

namespace WebAppAPI.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class SystemAccountController : ControllerBase
    {
        private readonly ISystemAccountService _aS;
        private readonly IJwtService _jwtService;
        
        public SystemAccountController(ISystemAccountService aS, IJwtService jwtService)
        {
            _aS = aS;
            _jwtService = jwtService;
        }
        [HttpGet]
        [EnableQuery]
        [Authorize(Roles = "Admin")] // Chấp nhận cả "Admin" và "3" cho tài khoản Admin
        public async Task<IActionResult> GetAll()
        {
            var accounts = await _aS.GetAllSystemAccountsAsync();
            return Ok(accounts);
        }
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginModel loginModel)
        {
            try
            {
                var user = await _aS.Login(loginModel.Email, loginModel.Password);
                if (user == null)
                {
                    return Unauthorized(new { message = "Email hoặc mật khẩu không đúng" });
                }

                // Tạo JWT token
                var token = _jwtService.GenerateToken(user);
                
                return Ok(new 
                {
                    token = token,
                    user = new 
                    {
                        accountId = user.AccountId,
                        accountName = user.AccountName,
                        accountEmail = user.AccountEmail,
                        accountRole = user.AccountRole
                    },
                    message = "Đăng nhập thành công"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Lỗi đăng nhập: " + ex.Message });
            }
        }
        [HttpGet("{id}")]
        [Authorize] // Yêu cầu đăng nhập
        public async Task<IActionResult> GetById(short id)
        {
            var account = await _aS.GetSystemAccountByIdAsync(id);
            return account == null ? NotFound() : Ok(account);
        }
        [HttpPost]
        [Authorize(Roles = "Admin")] // Chỉ Admin có thể tạo tài khoản mới
        public async Task<IActionResult> Add([FromBody] SystemAccount systemAccount)
        {
            if (systemAccount == null)
                return BadRequest("Thông tin tài khoản không được để trống.");
            await _aS.AddSystemAccountAsync(systemAccount);
            return CreatedAtAction(nameof(GetById), new { id = systemAccount.AccountId }, systemAccount);
        }
        [HttpPut]
        [Authorize(Roles = "Admin")] // Chỉ Admin có thể cập nhật tài khoản
        public async Task<IActionResult> Update([FromBody] SystemAccount systemAccount)
        {
            if (systemAccount == null)
                return BadRequest("Thông tin tài khoản không được để trống.");
            await _aS.UpdateSystemAccountAsync(systemAccount);
            return NoContent();
        }
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")] // Chỉ Admin có thể xóa tài khoản
        public async Task<IActionResult> Delete(short id)
        {
            try
            {
                await _aS.DeleteSystemAccountAsync(id);
                return NoContent();
            }
            catch (ArgumentException)
            {
                return NotFound("Không tìm thấy tài khoản.");
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPost("Any")]
        public async Task<IActionResult> Any([FromBody] SystemAccount systemAccount)
        {
            if (systemAccount == null)
                return BadRequest("System account cannot be null.");
            var existingAccount = await _aS.GetSystemAccountByIdAsync(systemAccount.AccountId);
            return existingAccount == null ? NotFound() : Ok(existingAccount);
        }
    }
}
