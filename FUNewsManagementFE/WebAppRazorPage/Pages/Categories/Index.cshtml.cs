using Microsoft.AspNetCore.Mvc.RazorPages;
using BusinessObject.Entities;
using Microsoft.AspNetCore.Mvc;

namespace FUNewsManagementSystem.Pages.Categories
{
    // Authorization is now handled by JWT middleware
    public class IndexModel : PageModel
    {
        private readonly HttpClient _httpClient;

        public IndexModel(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public IEnumerable<Category> Category { get; set; } = Enumerable.Empty<Category>();

        public async Task OnGetAsync()
        {
            // Data will be loaded via AJAX, so this can be empty or provide initial data
            Category = Enumerable.Empty<Category>();
        }

        // AJAX Handler for refresh table - now expects JWT token from client
        public async Task<IActionResult> OnGetRefreshTableAsync()
        {
            try
            {
                // The JWT middleware will handle authentication
                // HttpClient calls will need to include JWT token from client-side
                Category = await _httpClient.GetFromJsonAsync<List<Category>>("https://localhost:7126/api/Category");
                return Partial("_CategoryTableRows", Category);
            }
            catch (Exception)
            {
                return BadRequest("Failed to load categories");
            }
        }
    }
}
