using System.Security.Claims;
using CampusEvents.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;

namespace CampusEvents.Services;

public class FakeAccountService : IAccountService
{
    private const string Scheme = "Cookies";
    private static readonly string[] ValidRoles = { Roles.Student, Roles.Organizer, Roles.Admin };

    private readonly IHttpContextAccessor _http;
    private readonly PasswordHasher<AppUser> _hasher = new();
    private readonly List<AppUser> _users = new();
    private readonly object _lock = new();

    public FakeAccountService(IHttpContextAccessor http)
    {
        _http = http;
        Add(new AppUser { Id = "u-admin", FullName = "Admin User", Email = "admin@campus.edu", Role = Roles.Admin }, "Admin@123");
        Add(new AppUser { Id = "u-org", FullName = "Sara Organizer", Email = "org@campus.edu", Role = Roles.Organizer }, "Org@123");
        Add(new AppUser { Id = "u-stu", FullName = "Omar Student", Email = "student@campus.edu", Role = Roles.Student }, "Student@123");
    }

    private HttpContext Http => _http.HttpContext!;

    public int Count { get { lock (_lock) return _users.Count; } }

    public AppUser? Find(string id) { lock (_lock) return _users.FirstOrDefault(u => u.Id == id); }

    private AppUser? FindByEmail(string email) =>
        _users.FirstOrDefault(u => u.Email.Equals(email.Trim(), StringComparison.OrdinalIgnoreCase));

    private void Add(AppUser user, string password)
    {
        user.PasswordHash = _hasher.HashPassword(user, password);
        _users.Add(user);
    }

    public async Task<bool> SignInAsync(string email, string password, bool remember)
    {
        AppUser? user;
        lock (_lock) user = FindByEmail(email);
        if (user == null || _hasher.VerifyHashedPassword(user, user.PasswordHash, password) == PasswordVerificationResult.Failed)
            return false;
        await IssueCookie(user, remember);
        return true;
    }

    public async Task<(bool Ok, string Message)> RegisterStudentAsync(RegisterInput input)
    {
        var user = new AppUser { FullName = input.FullName.Trim(), Email = input.Email.Trim(), Phone = input.Phone, Role = Roles.Student };
        lock (_lock)
        {
            if (FindByEmail(input.Email) != null) return (false, "This email is already registered.");
            Add(user, input.Password);
        }
        await IssueCookie(user, false);
        return (true, "Account created.");
    }

    public Task SignOutAsync() => Http.SignOutAsync(Scheme);

    public Task<AppUser?> GetUserAsync(string id) => Task.FromResult(Find(id));

    public async Task<(bool Ok, string Message)> UpdateProfileAsync(string id, ProfileInput input)
    {
        var user = Find(id);
        if (user == null) return (false, "User not found.");
        lock (_lock) { user.FullName = input.FullName.Trim(); user.Phone = input.Phone; }

        if (Http.User.UserId() == id)
        {
            var auth = await Http.AuthenticateAsync(Scheme);
            await IssueCookie(user, auth.Properties?.IsPersistent ?? false);
        }
        return (true, "Profile updated.");
    }

    public Task<List<AppUser>> GetUsersAsync()
    {
        lock (_lock) return Task.FromResult(_users.OrderBy(u => u.FullName).ToList());
    }

    public Task<(bool Ok, string Message)> ChangeRoleAsync(string userId, string role, string currentUserId)
    {
        if (userId == currentUserId) return Task.FromResult((false, "You cannot change your own role."));
        var user = Find(userId);
        if (user == null || !ValidRoles.Contains(role)) return Task.FromResult((false, "Invalid request."));
        lock (_lock) user.Role = role;
        return Task.FromResult((true, $"{user.FullName} is now {role}. The change applies on their next sign-in."));
    }

    private Task IssueCookie(AppUser user, bool persistent)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id),
            new Claim(ClaimTypes.Name, user.FullName),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role)
        };
        var principal = new ClaimsPrincipal(new ClaimsIdentity(claims, Scheme));
        return Http.SignInAsync(Scheme, principal, new AuthenticationProperties { IsPersistent = persistent });
    }
}
