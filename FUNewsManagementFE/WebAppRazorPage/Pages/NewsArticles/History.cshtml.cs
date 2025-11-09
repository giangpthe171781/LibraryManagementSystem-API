using BusinessObject.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebAppRazorPage.Pages.NewsArticles
{
    public class HistoryModel : PageModel
    {
        public IEnumerable<NewsArticle> NewsArticles { get; set; } = Enumerable.Empty<NewsArticle>();

        public void OnGet()
        {
            // Data will be loaded via AJAX with JWT authentication
            // Initialize empty objects
        }
    }
}
