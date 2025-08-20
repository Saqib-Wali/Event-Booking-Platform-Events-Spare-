using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using soft20181_starter.Models;

namespace soft20181_starter.Pages
{
    public class EventsModel : PageModel
    {
        private readonly EventAppDbContext _context;

        public EventsModel(EventAppDbContext context)
        {
            _context = context;
        }

        public List<TheEvent> Events { get; set; }

        public async Task OnGetAsync()
        {
            Events = await _context.Events.ToListAsync();
        }
    }
}
