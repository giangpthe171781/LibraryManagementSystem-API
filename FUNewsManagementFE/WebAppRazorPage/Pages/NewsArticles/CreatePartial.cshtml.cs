using BusinessObject.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FUNewsManagementSystem.Pages.NewsArticles
{
    public class CreatePartialModel : PageModel
    {
        [BindProperty]
        public NewsArticle NewsArticle { get; set; } = new NewsArticle();

        [BindProperty]
        public List<int> TagIds { get; set; } = new List<int>();

        public SelectList CategoryList { get; set; }
        public MultiSelectList TagList { get; set; }

        public void OnGet()
        {
            // Data will be loaded via AJAX with JWT authentication
            // Same API endpoints:
            // - https://localhost:7126/api/Category/active
            // - https://localhost:7126/api/Tag
            // - https://localhost:7126/api/NewsArticle (POST)
            // Initialize empty objects
        }
    }
}