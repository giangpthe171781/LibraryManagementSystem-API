using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using BusinessObject.Entities;
using WebAppRazorPage.Model;

namespace FUNewsManagementSystem.Pages.Reports
{
    public class IndexModel : PageModel
    {
        [BindProperty(SupportsGet = true)]
        public DateTime? StartDate { get; set; }

        [BindProperty(SupportsGet = true)]
        public DateTime? EndDate { get; set; }

        public List<NewsArticle> NewsArticles { get; set; } = new List<NewsArticle>();
        public int CountArticles { get; set; } = 0;

        public Dictionary<string, int> CategoryStats { get; set; } = new Dictionary<string, int>();
        public Dictionary<string, int> StaffStats { get; set; } = new Dictionary<string, int>();

        public void OnGet(DateTime? startDate, DateTime? endDate)
        {
            StartDate = startDate;
            EndDate = endDate;
            // Data will be loaded via AJAX with JWT authentication
            // Initialize empty collections
        }
    }
}