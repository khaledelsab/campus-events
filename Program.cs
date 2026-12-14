using CampusEvents.Services;

var builder = WebApplication.CreateBuilder(args);

// ---------------- Razor Pages + Authorization ----------------
builder.Services.AddRazorPages(options =>
{
    // Hiding a link is NOT authorization, so we protect whole folders on the server.
    options.Conventions.AuthorizeFolder("/Student", "StudentOnly");
    options.Conventions.AuthorizeFolder("/Organizer", "OrganizerOrAdmin");
    options.Conventions.AuthorizeFolder("/Admin", "AdminOnly");
    options.Conventions.AuthorizePage("/Account/Profile");
});

builder.Services.AddAuthorization(o =>
{
    o.AddPolicy("StudentOnly", p => p.RequireRole("Student"));
    o.AddPolicy("OrganizerOrAdmin", p => p.RequireRole("Organizer", "Administrator"));
    o.AddPolicy("AdminOnly", p => p.RequireRole("Administrator"));
});

// BACKEND TODO: replace cookie auth with ASP.NET Core Identity (AddDefaultIdentity<ApplicationUser>().AddRoles<IdentityRole>()...)
builder.Services.AddAuthentication("Cookies").AddCookie("Cookies", o =>
{
    o.LoginPath = "/Account/Login";
    o.AccessDeniedPath = "/Account/AccessDenied";
});

// BACKEND TODO: replace FakeEventService with an EF Core implementation (EfEventService)
// and register DbContext + connection string like in Lab 9.
builder.Services.AddHttpContextAccessor();
builder.Services.AddSingleton<FakeAccountService>();
builder.Services.AddSingleton<IAccountService>(sp => sp.GetRequiredService<FakeAccountService>());
builder.Services.AddSingleton<IEventService, FakeEventService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");   // no stack traces for users
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapRazorPages();
app.Run();
