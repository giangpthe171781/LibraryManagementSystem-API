using BusinessObject.Entities;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FUNewsManagementSystem.Pages.Tags
{
    public class IndexModel : PageModel
    {
        public IEnumerable<Tag> Tags { get; set; } = Enumerable.Empty<Tag>();

        public void OnGet()
        {
            // Data will be loaded via AJAX with JWT authentication
            // Initialize empty collection
        }
    }
}
