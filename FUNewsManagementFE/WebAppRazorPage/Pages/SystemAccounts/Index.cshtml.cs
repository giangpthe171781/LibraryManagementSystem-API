using Microsoft.AspNetCore.Mvc.RazorPages;
using WebAppRazorPage.Model;

namespace FUNewsManagementSystem.Pages.SystemAccounts
{
    // Authorization is now handled by JWT middleware - Admin only
    public class IndexModel : PageModel
    {
        private readonly HttpClient _httpClient;

        public IndexModel(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public IEnumerable<SystemAccount> Accounts { get; set; } = Enumerable.Empty<SystemAccount>();

        public async Task OnGetAsync()
        {
            // Data will be loaded via AJAX, so initialize empty collection
            Accounts = Enumerable.Empty<SystemAccount>();
        }

    }
}
