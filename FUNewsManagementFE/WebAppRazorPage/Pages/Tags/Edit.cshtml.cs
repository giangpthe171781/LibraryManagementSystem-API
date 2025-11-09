using BusinessObject.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FUNewsManagementSystem.Pages.Tags
{
    public class EditModel : PageModel
    {
        [BindProperty]
        public Tag Tag { get; set; } = new Tag();

        public void OnGet(int? id)
        {
            // Data will be loaded via AJAX with JWT authentication
            // Initialize empty objects
        }
    }
}
