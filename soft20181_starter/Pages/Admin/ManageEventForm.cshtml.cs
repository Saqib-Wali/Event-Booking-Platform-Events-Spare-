using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using soft20181_starter.Models;

namespace soft20181_starter.Pages.Admin
{
    public class ManageEventFormModel : PageModel
    {
        private readonly EventAppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public ManageEventFormModel(EventAppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        [BindProperty]
        public TheEvent Event { get; set; } = new TheEvent();

        [BindProperty]
        public IFormFile? ImageFile { get; set; }

        public bool IsEditMode => Event?.Id > 0;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id.HasValue)
            {
                Event = await _context.Events.FindAsync(id);
                if (Event == null)
                    return NotFound();
            }
            else
            {
                Event = new TheEvent();
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            TheEvent existing = null;

            if (Event.Id > 0)
            {
                existing = await _context.Events.FindAsync(Event.Id);
                if (existing == null) return NotFound();
            }

            // Handle image upload
            if (ImageFile != null && ImageFile.Length > 0)
            {
                var uploadsFolder = Path.Combine(_env.WebRootPath, "images");
                Directory.CreateDirectory(uploadsFolder);

                var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(ImageFile.FileName);
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await ImageFile.CopyToAsync(stream);
                }

                Event.Image = $"/images/{uniqueFileName}";
            }
            else if (existing != null)
            {
                Event.Image = existing.Image;
            }

            if (existing != null)
            {
                existing.Name = Event.Name;
                existing.Price = Event.Price;
                existing.DateTime = Event.DateTime;
                existing.Location = Event.Location;
                existing.City = Event.City;
                existing.Category = Event.Category;
                existing.Description = Event.Description;
                existing.Image = Event.Image;
                existing.MaxAttendees = Event.MaxAttendees;
            }
            else
            {
                Event.CurrentAttendees = 0;
                _context.Events.Add(Event);
            }

            await _context.SaveChangesAsync();
            return RedirectToPage("ManageEvents");
        }
    }
}
