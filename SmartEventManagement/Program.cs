using Microsoft.EntityFrameworkCore;
using SmartEventSystem.Data;
using Microsoft.Extensions.DependencyInjection;
using SmartEventManagement.Data;

var builder = WebApplication.CreateBuilder(args);

// ✅ Add session service ONCE (before build)
builder.Services.AddSession();

builder.Services.AddDbContext<SmartEventManagementContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("SmartEventManagementContext")
    ?? throw new InvalidOperationException("Connection string 'SmartEventManagementContext' not found.")));

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllersWithViews();

var app = builder.Build();

app.UseStaticFiles();

app.UseRouting();

// ✅ Enable session middleware
app.UseSession();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();