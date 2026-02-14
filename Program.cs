using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using quizplay3.Data;
using quizplay3.Models;

var builder = WebApplication.CreateBuilder(args);

// Connection string
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Identity configuration
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 6;

    options.SignIn.RequireConfirmedAccount = false;
    options.SignIn.RequireConfirmedEmail = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// إعدادات الكوكي الخاصة بالـ Identity
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/auth_login_minimal";   // صفحة تسجيل الدخول
    options.AccessDeniedPath = "/Account/auth_login_minimal"; // صفحة رفض الوصول
    options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
    options.SlidingExpiration = true;
});

// --- إضافة خدمات الجلسة (Session) هنا ---
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // مدة بقاء الجلسة
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
// ----------------------------------------

builder.Services.AddControllersWithViews();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// --- تفعيل استخدام الجلسة (Session) هنا ---
app.UseSession();
// ----------------------------------------

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Seed roles at startup
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

    if (!roleManager.RoleExistsAsync("Admin").GetAwaiter().GetResult())
        roleManager.CreateAsync(new IdentityRole("Admin")).GetAwaiter().GetResult();

    if (!roleManager.RoleExistsAsync("User").GetAwaiter().GetResult())
        roleManager.CreateAsync(new IdentityRole("User")).GetAwaiter().GetResult();
}



app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// إذا ما لقى أي مسار مطابق، يحول لصفحة 404
app.MapControllerRoute(
    name: "fallback",
    pattern: "{*url}",
    defaults: new { controller = "Account", action = "auth_404_minimal" });

app.Run();
