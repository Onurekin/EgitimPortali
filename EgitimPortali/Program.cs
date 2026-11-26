using EgitimPortali.Data;
using EgitimPortali.Models;
using EgitimPortali.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped(
    typeof(IRepository<>),
    typeof(Repository<>));

builder.Services.AddScoped<IPasswordHasher<Admin>, PasswordHasher<Admin>>();

builder.Services.AddAuthentication(
    CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromHours(2);
        options.SlidingExpiration = true;
        options.Cookie.Name = "EgitimPortaliAuth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Cookie.SameSite = SameSiteMode.Lax;
    });

builder.Services.AddAuthorization();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
using (var scope = app.Services.CreateScope())
{
    var repository = scope.ServiceProvider
        .GetRequiredService<IRepository<Admin>>();

    var hasher = scope.ServiceProvider
        .GetRequiredService<IPasswordHasher<Admin>>();

    var username = app.Configuration["AdminSeed:Username"];
    var password = app.Configuration["AdminSeed:Password"];

    if (!string.IsNullOrWhiteSpace(username) &&
        !string.IsNullOrWhiteSpace(password))
    {
        var existingAdmin = await repository.FindAsync(
            a => a.Username == username);

        if (existingAdmin == null)
        {
            var admin = new Admin
            {
                Username = username,
                FullName = app.Configuration["AdminSeed:FullName"],
                IsActive = true
            };

            admin.PasswordHash =
                hasher.HashPassword(admin, password);

            await repository.AddAsync(admin);
            await repository.SaveAsync();
        }
    }
}
app.Run();