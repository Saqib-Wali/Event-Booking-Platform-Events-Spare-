using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using soft20181_starter.Models;

namespace soft20181_starter.Pages
{
    public class ContactModel : PageModel
    {
        private readonly EventAppDbContext _context;

        public ContactModel(EventAppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Contact ContactInfo { get; set; }

        public bool IsSuccess { get; set; } = false;

        public void OnGet(bool? success)
        {
            IsSuccess = success ?? false;
        }

        public IActionResult OnPost()
        {
            // If client or server validations fail, re-show the page with errors
            if (!ModelState.IsValid)
            {
                return Page();
            }

            // Save to DB
            _context.Contacts.Add(ContactInfo);
            _context.SaveChanges();

            // Clear the form and show success
            ModelState.Clear();
            ContactInfo = new Contact(); 
            IsSuccess = true;

            return Page();
        }
    }
}
