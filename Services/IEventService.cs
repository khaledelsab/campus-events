using CampusEvents.Models;

namespace CampusEvents.Services;

/// <summary>
/// THE CONTRACT BETWEEN FRONTEND AND BACKEND.
/// Frontend pages call only these methods. Backend team: create EfEventService : IEventService
/// using DbContext + EF Core, then change one line in Program.cs. No page needs to change.
/// </summary>
public interface IEventService
{
    // ---- Events (public) ----
    PagedResult<Event> SearchEvents(string? search, int? categoryId, DateTime? from, bool availableOnly, int page, int pageSize);
    List<Event> GetUpcoming(int take);
    Event? GetEvent(int id);                              // null if not found
    List<Category> GetCategories();

    // ---- Registration (rules: auth, no duplicates, not full/cancelled/past deadline; use a transaction to protect the last seat) ----
    (bool Ok, string Message) Register(int eventId, string studentId);
    (bool Ok, string Message) CancelRegistration(int registrationId, string studentId);
    EventRegistration? GetRegistration(int eventId, string studentId);
    List<EventRegistration> GetStudentRegistrations(string studentId);

    // ---- Organizer ----
    List<Event> GetOrganizerEvents(string userId, bool isAdmin);
    bool CanEdit(Event ev, string userId, bool isAdmin);   // owner or admin only
    (bool Ok, string Message, int Id) SaveEvent(EventInput input, string organizerId, string organizerName, bool isAdmin);
    (bool Ok, string Message) SetEventStatus(int eventId, EventStatus status, string userId, bool isAdmin);
    List<EventRegistration> GetEventRegistrations(int eventId);
    (bool Ok, string Message) MarkAttendance(int registrationId, AttendanceStatus status, string userId, bool isAdmin);

    // ---- Accounts (BACKEND: replace with Identity UserManager / SignInManager) ----
    AppUser? ValidateLogin(string email, string password);
    (bool Ok, string Message, AppUser? User) RegisterStudent(RegisterInput input);
    AppUser? GetUser(string id);
    (bool Ok, string Message) UpdateProfile(string id, ProfileInput input);

    // ---- Admin ----
    List<AppUser> GetUsers();
    (bool Ok, string Message) ChangeUserRole(string userId, string role);
    (bool Ok, string Message) AddCategory(Category c);
    (bool Ok, string Message) DeleteCategory(int id);
    ReportStats GetStats();
}
