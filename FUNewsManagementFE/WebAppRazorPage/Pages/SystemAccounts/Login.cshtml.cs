using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FUNewsManagementSystem.Pages.SystemAccounts
{
    public class LoginModel : PageModel
    {
        // This page now uses AJAX for authentication
        // All authentication logic is handled client-side with JWT tokens
        public void OnGet()
        {
            // Just render the page - authentication is handled by JavaScript
        }
    }
}
