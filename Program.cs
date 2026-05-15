using LibraryManagementSystem.Components;
using LibraryManagementSystem.Features.Data;
using Microsoft.EntityFrameworkCore;
using MudBlazor.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Components.Authorization;

var builder = WebApplication.CreateBuilder(args);

// MudBlazor
builder.Services.AddMudServices();

// Database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("SmartScheduling"),
        ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("SmartScheduling"))
    ));

// ✅ Authentication
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = CookieAuthenticationDefaults.AuthenticationScheme;
})
.AddCookie(options =>
{
    options.LoginPath = "/login";
    options.AccessDeniedPath = "/forbidden";
});

// ✅ Authorization
builder.Services.AddAuthorization();

// Razor Components
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddCascadingAuthenticationState();

// Repositories
builder.Services.AddScoped(typeof(LibraryManagementSystem.Features.Repositories.Interfaces.IBaseRepository<>), typeof(LibraryManagementSystem.Features.Repositories.Implementations.BaseRepository<>));
builder.Services.AddScoped<LibraryManagementSystem.Features.Repositories.Interfaces.IBookRepository, LibraryManagementSystem.Features.Repositories.Implementations.BookRepository>();
builder.Services.AddScoped<LibraryManagementSystem.Features.Repositories.Interfaces.IAuthorRepository, LibraryManagementSystem.Features.Repositories.Implementations.AuthorRepository>();
builder.Services.AddScoped<LibraryManagementSystem.Features.Repositories.Interfaces.IBorrowRepository, LibraryManagementSystem.Features.Repositories.Implementations.BorrowRepository>();
builder.Services.AddScoped<LibraryManagementSystem.Features.Repositories.Interfaces.IUserRepository, LibraryManagementSystem.Features.Repositories.Implementations.UserRepository>();

// Custom Services
builder.Services.AddScoped<LibraryManagementSystem.Services.Auth.IAuthService, LibraryManagementSystem.Services.Auth.AuthService>();
builder.Services.AddScoped<LibraryManagementSystem.Services.Auth.CustomAuthStateProvider>();
builder.Services.AddScoped<LibraryManagementSystem.Features.Services.Interfaces.IDashboardService, LibraryManagementSystem.Features.Services.Implementations.DashboardService>();
builder.Services.AddScoped<LibraryManagementSystem.Features.Services.Interfaces.IBookService, LibraryManagementSystem.Features.Services.Implementations.BookService>();
builder.Services.AddScoped<LibraryManagementSystem.Features.Services.Interfaces.IBorrowService, LibraryManagementSystem.Features.Services.Implementations.BorrowService>();

builder.Services.AddScoped<AuthenticationStateProvider>(sp =>
    sp.GetRequiredService<LibraryManagementSystem.Services.Auth.CustomAuthStateProvider>());

var app = builder.Build();

// Seed development user
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();

    var auth = scope.ServiceProvider.GetRequiredService<LibraryManagementSystem.Services.Auth.IAuthService>();
    await auth.EnsureSeedUserAsync();
}

// Pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.UseAntiforgery();

app.MapStaticAssets();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
