using BusinessObject.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FUNewsManagementSystem.Pages.Tags
{
    public class DetailsModel : PageModel
    {
        [BindProperty]
        public Tag Tag { get; set; } = new Tag();

        public void OnGet(int? id)
        {
            // Data will be loaded via AJAX with JWT authentication
            // Same API endpoint: https://localhost:7126/api/Tag/{id}
            // Initialize empty objects
        }
    }
}
