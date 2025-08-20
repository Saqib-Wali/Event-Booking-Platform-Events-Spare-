using Microsoft.AspNetCore.Mvc.RazorPages;
using soft20181_starter.Models;
using System.Linq;

namespace soft20181_starter.Pages.Admin
{
    public class ReportsModel : PageModel
    {
        private readonly EventAppDbContext _context;

        public ReportsModel(EventAppDbContext context)
        {
            _context = context;
        }

        public int ContactMessagesCount { get; set; }
        public int BookingsCount { get; set; }

        public void OnGet()
        {
            ContactMessagesCount = _context.Contacts.Count();
            BookingsCount = _context.EventBookings.Count(); 
        }
    }
}
