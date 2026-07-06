// ============================================================
//  Grand Luxe Hotel Management System — Program.cs
//  ASP.NET Core MVC (.NET 8)
// ============================================================

using GrandLuxeHotel.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ── Add MVC with Razor Views ─────────────────────────────
builder.Services.AddControllersWithViews();

// ── Entity Framework Core + SQL Server ──────────────────
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// ── Session configuration ────────────────────────────────
builder.Services.AddDistributedMemoryCache();          // in-memory session store
builder.Services.AddSession(options =>
{
    options.IdleTimeout        = TimeSpan.FromMinutes(30); // session expires after 30 min idle
    options.Cookie.HttpOnly    = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
});

// ── HttpContext accessor (needed in filters) ─────────────
builder.Services.AddHttpContextAccessor();

var app = builder.Build();

// ── Seed database ────────────────────────────────────────
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.EnsureCreated();           // creates schema if it does not exist
    DbSeeder.Seed(db);                     // seed default admin + rooms
}

// ── Middleware pipeline ──────────────────────────────────
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();          // serve wwwroot/
app.UseRouting();
app.UseSession();              // session middleware — must be before MapControllerRoute
app.UseAuthorization();

// ── Default routing ──────────────────────────────────────
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
