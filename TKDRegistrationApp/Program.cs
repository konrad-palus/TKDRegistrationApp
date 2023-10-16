using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TKDRegistrationApp.Data;
using TKDRegistrationApp.Data.Seeder;
using TKDRegistrationApp.Implementations;
using TKDRegistrationApp.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite("Data Source=Database.db"));

builder.Services.AddDefaultIdentity<IdentityUser>()
    .AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<ICsvService, CsvService>();
builder.Services.AddControllersWithViews();

builder.Services.Configure<IdentityOptions>(options =>
{
    // User
    options.User.RequireUniqueEmail = true;
    // Password - DEVELOPMENT only
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 3;
    options.Password.RequireDigit = false;
    // Email and signin - DEVELOPMENT only
    options.SignIn.RequireConfirmedEmail = false;
    options.SignIn.RequireConfirmedPhoneNumber = false;
});

// Cookies
builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.Name = "TKDCookie";
    options.Cookie.HttpOnly = true;
    options.ExpireTimeSpan = TimeSpan.FromDays(14);
    options.LoginPath = "/Identity/Account/Login";
    options.SlidingExpiration = true;
});

var app = builder.Build();

using var scope = app.Services.CreateScope();
using var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
using var manager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
dbContext.Database.EnsureCreated();
Seeder.Seed(dbContext);


app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();

app.Run();
