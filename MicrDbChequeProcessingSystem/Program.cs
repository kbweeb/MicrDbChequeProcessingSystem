using Microsoft.EntityFrameworkCore;
using MicrDbChequeProcessingSystem.Data; // your data namespace

var builder = WebApplication.CreateBuilder(args);

// ✅ 1. Get the connection string from appsettings.json
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// ✅ 2. Register the MicrDbContext with dependency injection
builder.Services.AddDbContext<MicrDbContext>(options =>
    options.UseSqlServer(connectionString));

// ✅ 3. Add controllers and views
builder.Services.AddControllersWithViews();

var app = builder.Build();

// ✅ 4. Configure the HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles(); // Important to serve static assets like CSS, JS, images

app.UseRouting();
app.UseAuthorization();

// ✅ 5. Default route configuration
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
