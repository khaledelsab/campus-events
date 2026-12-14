using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CampusEvents.Models;

public enum EventStatus { Draft, Published, Cancelled }
public enum RegistrationStatus { Confirmed, Cancelled }
public enum AttendanceStatus { NotRecorded, Attended, Absent }

public static class Roles
{
    public const string Student = "Student";
    public const string Organizer = "Organizer";
    public const string Admin = "Administrator";
}

public class Category
{
    public int Id { get; set; }
    [Required, StringLength(60)] public string Name { get; set; } = "";
    [StringLength(250)] public string? Description { get; set; }
}

// BACKEND: this becomes ApplicationUser : IdentityUser (FullName, Phone, ...). Role comes from Identity roles.
public class AppUser
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string? Phone { get; set; }
    public string Role { get; set; } = Roles.Student;
}

public class Event
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public string? Requirements { get; set; }
    public int CategoryId { get; set; }
    public Category? Category { get; set; }
    public string OrganizerId { get; set; } = "";
    public string OrganizerName { get; set; } = "";
    public string Venue { get; set; } = "";
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int Capacity { get; set; }
    public DateTime RegistrationDeadline { get; set; }
    public EventStatus Status { get; set; } = EventStatus.Draft;

    // BACKEND: compute from EventRegistrations where Status == Confirmed (keep [NotMapped] or use a projection)
    [NotMapped] public int ConfirmedCount { get; set; }
    [NotMapped] public int SeatsLeft => Math.Max(0, Capacity - ConfirmedCount);
    [NotMapped] public bool IsRegistrationOpen =>
        Status == EventStatus.Published && SeatsLeft > 0 && DateTime.Now <= RegistrationDeadline;
}

public class EventRegistration
{
    public int Id { get; set; }
    public int EventId { get; set; }
    public Event? Event { get; set; }
    public string StudentId { get; set; } = "";
    public string StudentName { get; set; } = "";
    public string StudentEmail { get; set; } = "";
    public DateTime RegistrationDate { get; set; } = DateTime.Now;
    public RegistrationStatus Status { get; set; } = RegistrationStatus.Confirmed;
    public AttendanceStatus Attendance { get; set; } = AttendanceStatus.NotRecorded; // BACKEND: separate Attendance table
}

// ---------- View models (form inputs) ----------
public class EventInput : IValidatableObject
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Title is required"), StringLength(120, MinimumLength = 3)]
    public string Title { get; set; } = "";

    [Required(ErrorMessage = "Description is required"), StringLength(2000, MinimumLength = 10)]
    public string Description { get; set; } = "";

    [StringLength(500)] public string? Requirements { get; set; }

    [Display(Name = "Category"), Range(1, int.MaxValue, ErrorMessage = "Please choose a category")]
    public int CategoryId { get; set; }

    [Required, StringLength(120)] public string Venue { get; set; } = "";

    [Display(Name = "Start")] public DateTime StartDate { get; set; } = DateTime.Today.AddDays(14).AddHours(10);
    [Display(Name = "End")] public DateTime EndDate { get; set; } = DateTime.Today.AddDays(14).AddHours(12);

    [Range(1, 5000, ErrorMessage = "Capacity must be between 1 and 5000")]
    public int Capacity { get; set; } = 50;

    [Display(Name = "Registration deadline")]
    public DateTime RegistrationDeadline { get; set; } = DateTime.Today.AddDays(13);

    public IEnumerable<ValidationResult> Validate(ValidationContext ctx)
    {
        if (Id == 0 && StartDate <= DateTime.Now)
            yield return new ValidationResult("Start date must be in the future.", new[] { nameof(StartDate) });
        if (EndDate <= StartDate)
            yield return new ValidationResult("End date must be later than start date.", new[] { nameof(EndDate) });
        if (RegistrationDeadline > StartDate)
            yield return new ValidationResult("Deadline must be before the event starts.", new[] { nameof(RegistrationDeadline) });
    }
}

public class LoginInput
{
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required, DataType(DataType.Password)] public string Password { get; set; } = "";
    [Display(Name = "Remember me")] public bool RememberMe { get; set; }
}

public class RegisterInput
{
    [Required, StringLength(80, MinimumLength = 3), Display(Name = "Full name")] public string FullName { get; set; } = "";
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Phone] public string? Phone { get; set; }
    [Required, StringLength(50, MinimumLength = 6), DataType(DataType.Password)] public string Password { get; set; } = "";
    [Required, DataType(DataType.Password), Compare(nameof(Password), ErrorMessage = "Passwords do not match"), Display(Name = "Confirm password")]
    public string ConfirmPassword { get; set; } = "";
}

public class ProfileInput
{
    [Required, StringLength(80, MinimumLength = 3), Display(Name = "Full name")] public string FullName { get; set; } = "";
    [Phone] public string? Phone { get; set; }
}

public class PagedResult<T>
{
    public List<T> Items { get; set; } = new();
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int Total { get; set; }
    public int TotalPages => (int)Math.Ceiling(Total / (double)Math.Max(1, PageSize));
}

public class CategoryCount
{
    public string Category { get; set; } = "";
    public int Events { get; set; }
}

// One row of the per-event table in the dashboard
public class EventReportRow
{
    public int EventId { get; set; }
    public string Title { get; set; } = "";
    public DateTime StartDate { get; set; }
    public int Capacity { get; set; }
    public int Registered { get; set; }
    public int SeatsLeft { get; set; }
    public int Attended { get; set; }
    public int Absent { get; set; }
}

public class ReportStats
{
    public int TotalEvents { get; set; }
    public int PublishedEvents { get; set; }
    public int TotalRegistrations { get; set; }
    public int TotalSeatsLeft { get; set; }
    public int Attended { get; set; }
    public int Absent { get; set; }
    public int UsersCount { get; set; }
    public List<CategoryCount> ByCategory { get; set; } = new();
    public List<EventReportRow> Rows { get; set; } = new();
}
