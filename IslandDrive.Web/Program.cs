using IslandDrive.Web.Services;
using IslandDrive.Web.Authorization;
using IslandDrive.Web.Data;
using IslandDrive.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<IslandDriveContext>(options => options.UseInMemoryDatabase("IslandDrive"));
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequiredLength = 8;
    options.User.RequireUniqueEmail = true;
})
    .AddEntityFrameworkStores<IslandDriveContext>()
    .AddDefaultTokenProviders();
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
});
builder.Services.AddSingleton<IAuthorizationHandler, BookingAuthorizationHandler>();
builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new Microsoft.AspNetCore.Authorization.AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser().Build();
    options.AddPolicy("BookingView", policy => policy.Requirements.Add(new BookingRequirement("view")));
    options.AddPolicy("BookingCheckout", policy => policy.Requirements.Add(new BookingRequirement("checkout")));
    options.AddPolicy("BookingCheckin", policy => policy.Requirements.Add(new BookingRequirement("checkin")));
});


builder.Services.AddSingleton<IBookingService, BookingService>();
builder.Services.AddSingleton<IVehicleService, VehicleService>();
var app = builder.Build();

using (var scope = app.Services.CreateScope())
    await IdentitySeeder.SeedAsync(scope.ServiceProvider);

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "calendar",
    pattern: "calendar/{year:int:range(2020,2100)}/{month:int:range(1,12)?}",
    defaults: new {controller="Calendar", action="Index"});

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
