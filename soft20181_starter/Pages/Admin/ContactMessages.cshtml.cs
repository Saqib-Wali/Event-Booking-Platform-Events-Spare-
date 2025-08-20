using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using soft20181_starter.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace soft20181_starter.Pages.Admin
{
    public class ContactMessagesModel : PageModel
    {
        private readonly EventAppDbContext _context;

        public ContactMessagesModel(EventAppDbContext context)
        {
            _context = context;
        }

        // Holds the list of contact messages
        public List<Contact> ContactMessages { get; set; } = new();

        public void OnGet()
        {
            // Fetch all contact messages from the database
            ContactMessages = _context.Contacts.ToList();
        }

        // This handler is called when the "Delete" button is clicked
        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            var contact = await _context.Contacts.FindAsync(id);
            if (contact != null)
            {
                _context.Contacts.Remove(contact);
                await _context.SaveChangesAsync();
            }

            // Redirect back to the same page to refresh the list
            return RedirectToPage();
        }
    }
}
