using System.Security.Claims;
using CampusEvents.Models;

namespace CampusEvents.Services;

public static class UserExtensions
{
    public static string UserId(this ClaimsPrincipal u) => u.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
    public static string GetRole(this ClaimsPrincipal u) => u.FindFirstValue(ClaimTypes.Role) ?? "";
    public static bool IsAdmin(this ClaimsPrincipal u) => u.IsInRole(Roles.Admin);
}
