using BusinessObject.Entities;
using BusinessObject.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebAppAPI.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class NewsArticleController : ControllerBase
    {
        private readonly INewsArticleService _naS;
        public NewsArticleController(INewsArticleService naS)
        {
            _naS = naS;
        }
        [HttpGet]
        [AllowAnonymous] // Cho phép xem danh sách bài viết công khai không cần đăng nhập
        public async Task<IActionResult> GetAllNewsArticles()
        {
            var newsArticles = await _naS.GetAllNewsArticlesAsync();
            return Ok(newsArticles);
        }
        [HttpGet("staff/{staffId}")]
        [Authorize(Roles = "Staff")] // Admin và Staff có thể xem bài viết theo Staff ID
        public async Task<IActionResult> GetNewsArticleByStaffId(short staffId)
        {
            var newsArticles = await _naS.GetNewsArticleByStaffIdAsync(staffId);
            return Ok(newsArticles);
        }
        [HttpGet("{id}")]
        [AllowAnonymous] // Cho phép xem chi tiết bài viết công khai không cần đăng nhập
        public async Task<IActionResult> GetNewsArticleById(string id)
        {
            var newsArticle = await _naS.GetNewsArticleByIdAsync(id);
            if (newsArticle == null)
            {
                return NotFound();
            }
            return Ok(newsArticle);
        }
        [HttpPost]
        [Authorize(Roles = "Staff")] // Admin và Staff có thể tạo bài viết mới
        public async Task<IActionResult> CreateNewsArticle([FromBody] NewArticleModel model)
        {
            if (model?.NewsArticle == null || model.TagIds == null || !model.TagIds.Any())
            {
                return BadRequest("Thông tin bài viết hoặc tag không hợp lệ.");
            }
            await _naS.AddNewsArticleAsync(model.NewsArticle, model.TagIds);
            return CreatedAtAction(nameof(GetNewsArticleById), new { id = model.NewsArticle.NewsArticleId }, model.NewsArticle);
        }
        [HttpPut("v1")]
        [Authorize(Roles = "Staff")] // Admin và Staff có thể cập nhật bài viết
        public async Task<IActionResult> UpdateNewsArticle([FromBody] NewArticleModel model)
        {
            if (model.NewsArticle == null || model.TagIds == null || !model.TagIds.Any())
            {
                return BadRequest("Thông tin bài viết hoặc tag không hợp lệ.");
            }
            await _naS.UpdateNewsArticleAsync(model.NewsArticle, model.TagIds);
            return NoContent();
        }
        [HttpPut("{id}")]
        [Authorize(Roles = "Staff")] // Admin và Staff có thể cập nhật bài viết
        public async Task<IActionResult> UpdateNewsArticle(short id, [FromBody] NewsArticle newsArticle)
        {
            if (newsArticle == null)
            {
                return BadRequest("Thông tin bài viết không hợp lệ.");
            }
            await _naS.UpdateNewsArticleAsync(newsArticle);
            return NoContent();
        }
        [HttpDelete("{id}")]
        [Authorize(Roles = "Staff")] // Chỉ Admin có thể xóa bài viết
        public async Task<IActionResult> DeleteNewsArticle(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return BadRequest("ID không hợp lệ.");
            }
            await _naS.DeleteNewsArticleAsync(id);
            return NoContent();
        }
        [HttpGet("active")]
        [AllowAnonymous] // Cho phép xem bài viết active công khai
        public async Task<IActionResult> GetActiveNewsArticles()
        {
            var activeNews = await _naS.GetActiveNewsForLecturerAsync();
            return Ok(activeNews);
        }
    }
}
