using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using BusinessObject.Entities;

namespace FUNewsManagementSystem.Pages.Categories
{
    public class CreateModel : PageModel
    {
        [BindProperty]
        public Category Category { get; set; } = new Category();

        public void OnGet()
        {
            // Data will be loaded via AJAX with JWT authentication
            // Initialize empty objects
        }
    }
}
