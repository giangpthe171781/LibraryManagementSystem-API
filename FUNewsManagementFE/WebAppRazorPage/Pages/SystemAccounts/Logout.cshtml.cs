using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FUNewsManagementSystem.Pages.SystemAccounts
{
    public class LogoutModel : PageModel
    {
        // Logout is now handled client-side with JWT tokens
        // This endpoint is kept for compatibility but redirects to login
        public IActionResult OnGet()
        {
            return RedirectToPage("/SystemAccounts/Login");
        }
        
        public IActionResult OnPost()
        {
            return RedirectToPage("/SystemAccounts/Login");
        }
    }
}
