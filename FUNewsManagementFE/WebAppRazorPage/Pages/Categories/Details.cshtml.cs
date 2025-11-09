using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using BusinessObject.Entities;

namespace FUNewsManagementSystem.Pages.Categories
{
    public class DetailsModel : PageModel
    {
        [BindProperty]
        public Category Category { get; set; } = new Category();

        public void OnGet(short? id)
        {
            // Data will be loaded via AJAX with JWT authentication
            // Same API endpoint: https://localhost:7126/api/Category/{id}
            // Initialize empty objects
        }
    }
}
