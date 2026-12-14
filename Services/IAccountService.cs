using CampusEvents.Models;

namespace CampusEvents.Services;

public interface IAccountService
{
    Task<bool> SignInAsync(string email, string password, bool remember);
    Task<(bool Ok, string Message)> RegisterStudentAsync(RegisterInput input);
    Task SignOutAsync();
    Task<AppUser?> GetUserAsync(string id);
    Task<(bool Ok, string Message)> UpdateProfileAsync(string id, ProfileInput input);
    Task<List<AppUser>> GetUsersAsync();
    Task<(bool Ok, string Message)> ChangeRoleAsync(string userId, string role, string currentUserId);
}
