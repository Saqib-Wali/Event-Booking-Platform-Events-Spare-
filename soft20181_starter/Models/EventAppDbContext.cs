using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace soft20181_starter.Models
{
    public class EventAppDbContext : IdentityDbContext<AppUser>
    {
        public EventAppDbContext(DbContextOptions<EventAppDbContext> options)
            : base(options) { }

        public DbSet<Contact> Contacts { get; set; }
        public DbSet<TheEvent> Events { get; set; }

        public DbSet<EventBooking> EventBookings { get; set; }

        public DbSet<FavoriteEvent> FavoriteEvents { get; set; }


    }
}
