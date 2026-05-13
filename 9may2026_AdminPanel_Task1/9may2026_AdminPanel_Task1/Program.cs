using _7may2026_FTB_DB_Task3.DAL;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<DewiDbContext>(options =>
{
    options.UseSqlServer("Server=DESKTOP-Q400V6O;Database=DewiDb;Trusted_Connection=True;TrustServerCertificate=True;");
});
var app = builder.Build();
app.MapControllerRoute(
            name: "areas",
            pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}"
          );
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}"
    );
app.UseStaticFiles();
app.Run();
