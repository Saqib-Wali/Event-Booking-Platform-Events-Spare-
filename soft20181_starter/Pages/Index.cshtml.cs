using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using soft20181_starter.Models;
using Microsoft.EntityFrameworkCore;

namespace soft20181_starter.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;
        private readonly EventAppDbContext _context;

        public IndexModel(ILogger<IndexModel> logger, EventAppDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public List<TheEvent> FeaturedEvents { get; set; } = new List<TheEvent>();

        public async Task OnGetAsync()
        {
            FeaturedEvents = await _context.Events
                .Where(e => e.IsFeatured)
                .OrderByDescending(e => e.DateTime)
                .Take(3) 
                .ToListAsync();
        }
    }
}
