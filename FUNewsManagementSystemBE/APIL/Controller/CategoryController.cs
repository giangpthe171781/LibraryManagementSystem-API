using BusinessObject.Entities;
using FUNews.BLL.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebAppAPI.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _cS;
        public CategoryController(ICategoryService cS)
        {
            _cS = cS;
        }
        [HttpGet]
        [Authorize(Roles = "Admin,Staff")] // Admin và Staff có thể xem tất cả danh mục
        public async Task<IActionResult> GetAllCategories()
        {
            var categories = await _cS.GetAllCategoriesAsync();
            return Ok(categories);
        }
        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Staff")] // Cho phép xem chi tiết danh mục công khai
        public async Task<IActionResult> GetCategoryById(short id)
        {
            var category = await _cS.GetCategoryByIdAsync(id);
            if (category == null)
                return NotFound();
            return Ok(category);
        }
        [HttpPost]
        [Authorize(Roles = "Admin")] // Chỉ Admin có thể tạo danh mục mới
        public async Task<IActionResult> AddCategory([FromBody] Category category)
        {
            if (category == null)
                return BadRequest("Thông tin danh mục không được để trống.");
            await _cS.AddCategoryAsync(category);
            return CreatedAtAction(nameof(GetCategoryById), new { id = category.CategoryId }, category);
        }
        [HttpPut]
        [Authorize(Roles = "Admin")] // Chỉ Admin có thể cập nhật danh mục
        public async Task<IActionResult> UpdateCategory([FromBody] Category category)
        {
            if (category == null)
                return BadRequest("Thông tin danh mục không được để trống.");
            await _cS.UpdateCategoryAsync(category);
            return NoContent();
        }
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")] // Chỉ Admin có thể xóa danh mục
        public async Task<IActionResult> DeleteCategory(short id)
        {
            try
            {
                await _cS.DeleteCategoryAsync(id);
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (ArgumentException)
            {
                return NotFound();
            }
        }
        [HttpGet("active")]
        [AllowAnonymous] // Cho phép truy cập không cần đăng nhập để xem danh mục active
        public async Task<IActionResult> GetActiveCategories()
        {
            var activeCategories = await _cS.GetActiveCategoriesAsync();
            return Ok(activeCategories);
        }
    }
}
