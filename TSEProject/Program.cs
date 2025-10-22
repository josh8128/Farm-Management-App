using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Infrastructure;
using TSEProject.Data;
using Microsoft.AspNetCore.Session;

var builder = WebApplication.CreateBuilder(args);

// Register MySQL and DbContext
builder.Services.AddDbContext<FarmDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("FarmDb"),
        ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("FarmDb"))
    ));

// Add Razor Pages and Session BEFORE building the app
builder.Services.AddRazorPages();
builder.Services.AddSession();

var app = builder.Build();

app.UseStaticFiles();

app.UseRouting();

// Enable session BEFORE authorization
app.UseSession();

app.UseAuthorization();

app.MapRazorPages();
app.Run();
