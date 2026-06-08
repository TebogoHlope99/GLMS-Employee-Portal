using GLMS.Data;
using GLMS.Services.Contracts;
using GLMS.Services.Currency;
using GLMS.Services.Observers;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

// Add DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add Authentication with Cookies (FIX: Added missing authentication)
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/EmployeeAuth/Login";
        options.LogoutPath = "/EmployeeAuth/Logout";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Cookie.SameSite = SameSiteMode.Strict;
    });

// Register HTTP Client for API calls
builder.Services.AddHttpClient<LiveExchangeRateStrategy>();

// Register Strategy Pattern
builder.Services.AddScoped<ICurrencyConversionStrategy, LiveExchangeRateStrategy>();

// Register Factory Pattern
builder.Services.AddSingleton<ContractFactoryResolver>();

// Register Observer Pattern
builder.Services.AddSingleton<ContractStatusTracker>();
builder.Services.AddScoped<IContractObserver, BillingNotifier>();
builder.Services.AddScoped<IContractObserver, DispatchUpdater>();
builder.Services.AddScoped<IContractObserver, ComplianceLogger>();

// Add services to the container
builder.Services.AddControllersWithViews();

// Build App 
var app = builder.Build();

// Security Headers Middleware
app.Use(async (context, next) =>
{
    context.Response.Headers.Append("X-Frame-Options", "DENY");
    context.Response.Headers.Append("X-Content-Type-Options", "nosniff");
    context.Response.Headers.Append("X-XSS-Protection", "1; mode=block");
    context.Response.Headers.Append("Referrer-Policy", "strict-origin-when-cross-origin");
    context.Response.Headers.Append("Content-Security-Policy",
        "default-src 'self'; script-src 'self' https://code.jquery.com; style-src 'self' https://cdn.jsdelivr.net;");
    await next();
});

// Configure Pipeline 
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();  // HSTS for MITM protection
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// IMPORTANT: Order matters - Authentication before Authorization
app.UseAuthentication(); 
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Run App 
app.Run();