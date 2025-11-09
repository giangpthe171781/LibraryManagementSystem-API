using BusinessObject.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FUNewsManagementSystem.Pages.Categories
{
    public class DeleteModel : PageModel
    {
        [BindProperty]
        public Category Category { get; set; } = new Category();

        public void OnGet(short? id)
        {
            // Data will be loaded via AJAX with JWT authentication
            // Initialize empty objects
        }
    }
}
