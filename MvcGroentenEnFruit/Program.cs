using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MvcGroentenEnFruit.Data;
using System;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
//var connectionString = builder.Configuration.GetConnectionString("GFDb");
var connectionString = builder.Configuration.GetConnectionString("GFDb-identity");
builder.Services.AddDbContext<GFDbContext>(options => options.UseSqlServer(connectionString));
builder.Services.AddIdentity<IdentityUser, IdentityRole>()
    .AddEntityFrameworkStores<GFDbContext>();
builder.Services.Configure<IdentityOptions>(options =>
    {
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = false;
        options.Password.RequireUppercase = false;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequiredLength = 4;
    });
var app = builder.Build();

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

var task = SeedData.EnsurePopulatedAsync(app);

app.Run();
