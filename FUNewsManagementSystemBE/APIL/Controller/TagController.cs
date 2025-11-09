using BusinessObject.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebAppAPI.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class TagController : ControllerBase
    {
        private readonly ITagService _tS;
        public TagController(ITagService tS)
        {
            _tS = tS;
        }
        [HttpGet]
        [Authorize(Roles = "Staff,2,3")] // Admin và Staff có thể xem tất cả tag
        public async Task<IActionResult> GetAllTags()
        {
            var tags = await _tS.GetAllTagsAsync();
            return Ok(tags);
        }
        [HttpGet("{id}")]
        [Authorize] // Yêu cầu đăng nhập để xem chi tiết tag
        public async Task<IActionResult> GetTagById(int id)
        {
            var tag = await _tS.GetTagByIdAsync(id);
            if (tag == null)
                return NotFound();
            return Ok(tag);
        }
        [HttpPost]
        [Authorize(Roles = "Staff,2,3")] // Admin và Staff có thể tạo tag mới
        public async Task<IActionResult> AddTag([FromBody] Tag tag)
        {
            if (tag == null)
                return BadRequest("Thông tin tag không được để trống");
            await _tS.AddTagAsync(tag);
            return CreatedAtAction(nameof(GetTagById), new { id = tag.TagId }, tag);
        }
        [HttpPut]
        [Authorize(Roles = "Staff,2,3")] // Admin và Staff có thể cập nhật tag
        public async Task<IActionResult> UpdateTag([FromBody] Tag tag)
        {
            if (tag == null)
                return BadRequest("Thông tin tag không được để trống");
            await _tS.UpdateTagAsync(tag);
            return NoContent();
        }
        [HttpDelete("{id}")]
        [Authorize(Roles = "Staff")] // Chỉ Admin có thể xóa tag
        public async Task<IActionResult> DeleteTag(int id)
        {
            var existingTag = await _tS.GetTagByIdAsync(id);
            if (existingTag == null)
                return NotFound();
            try
            {
                await _tS.DeleteTagAsync(id);
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpGet("MaxId")]
        [Authorize(Roles = "Staff,2,3")] // Admin và Staff có thể lấy MaxId của tag
        public async Task<IActionResult> GetMaxTagId()
        {
            var tags = await _tS.GetAllTagsAsync();
            if (tags == null || !tags.Any())
                return NotFound("Không tìm thấy tag nào.");
            var maxId = tags.Max(t => t.TagId);
            return Ok(maxId);
        }
    }
}
