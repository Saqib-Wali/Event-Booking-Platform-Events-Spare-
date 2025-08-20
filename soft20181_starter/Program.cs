using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using soft20181_starter.Models;

var builder = WebApplication.CreateBuilder(args);

// Register DbContext with SQLite
builder.Services.AddDbContext<EventAppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Default")));

// Add Identity
builder.Services.AddIdentity<AppUser, IdentityRole>(options =>
{

    options.SignIn.RequireConfirmedAccount = false;
})
.AddEntityFrameworkStores<EventAppDbContext>()
.AddDefaultTokenProviders()
.AddDefaultUI();

// Add Razor Pages
builder.Services.AddRazorPages();

var app = builder.Build();

// ROLES 
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

    string[] roles = { "Admin", "User", "Manager" };

    foreach (var role in roles)
    {
        bool roleExists = roleManager.RoleExistsAsync(role).GetAwaiter().GetResult();
        if (!roleExists)
        {
            // Create the role if it doesn't exist
            roleManager.CreateAsync(new IdentityRole(role)).GetAwaiter().GetResult();
        }
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();
app.Run();
