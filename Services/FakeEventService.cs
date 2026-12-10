using CampusEvents.Models;

namespace CampusEvents.Services;

/// <summary>
/// In-memory demo data so the frontend works without a database.
/// BACKEND TEAM: delete this file once EfEventService is ready.
/// Demo logins:  admin@campus.edu / Admin@123   org@campus.edu / Org@123   student@campus.edu / Student@123
/// </summary>
public class FakeEventService : IEventService
{
    private readonly object _lock = new();
    private readonly List<Category> _cats = new();
    private readonly List<AppUser> _users = new();
    private readonly List<Event> _events = new();
    private readonly List<EventRegistration> _regs = new();
    private int _nextEvent = 1, _nextCat = 1, _nextReg = 1;

    public FakeEventService()
    {
        foreach (var (n, d) in new[] {
            ("Technology", "Coding, AI and engineering workshops"),
            ("Career", "CV clinics, interviews and career fairs"),
            ("Arts & Culture", "Music, theatre and design"),
            ("Sports", "Tournaments and fitness sessions") })
            _cats.Add(new Category { Id = _nextCat++, Name = n, Description = d });

        _users.Add(new AppUser { Id = "u-admin", FullName = "Admin User", Email = "admin@campus.edu", Password = "Admin@123", Role = Roles.Admin });
        _users.Add(new AppUser { Id = "u-org", FullName = "Sara Organizer", Email = "org@campus.edu", Password = "Org@123", Role = Roles.Organizer });
        _users.Add(new AppUser { Id = "u-stu", FullName = "Omar Student", Email = "student@campus.edu", Password = "Student@123", Role = Roles.Student });

        var titles = new (string t, int cat, string venue, int days, int cap)[] {
            ("ASP.NET Core Razor Pages Workshop", 1, "Lab 3, Engineering Building", 5, 30),
            ("Intro to Machine Learning", 1, "Hall A", 9, 60),
            ("CV & LinkedIn Clinic", 2, "Career Center", 3, 25),
            ("Annual Career Fair 2026", 2, "Main Auditorium", 20, 300),
            ("Open Mic Night", 3, "Student Theatre", 7, 80),
            ("Poster Design with Figma", 3, "Design Studio", 12, 20),
            ("Inter-Faculty Football Cup", 4, "University Stadium", 15, 200),
            ("Morning Yoga on the Lawn", 4, "Central Lawn", 2, 15),
            ("SQL Server for Beginners", 1, "Lab 1", 11, 3),
        };
        foreach (var x in titles)
        {
            var start = DateTime.Today.AddDays(x.days).AddHours(10);
            _events.Add(new Event {
                Id = _nextEvent++, Title = x.t, CategoryId = x.cat, Venue = x.venue,
                Description = "Join us for " + x.t + ". A hands-on session designed for university students of all levels. Bring your laptop, your questions and your friends. Certificates of attendance are provided.",
                Requirements = "Student ID card. Laptop recommended for workshops.",
                OrganizerId = "u-org", OrganizerName = "Sara Organizer",
                StartDate = start, EndDate = start.AddHours(3), Capacity = x.cap,
                RegistrationDeadline = start.AddDays(-1), Status = EventStatus.Published });
        }
        _events.Add(new Event { Id = _nextEvent++, Title = "Hackathon 2027 (Draft)", CategoryId = 1, Venue = "Innovation Hub",
            Description = "Draft event not visible to visitors yet. Details coming soon.", OrganizerId = "u-org", OrganizerName = "Sara Organizer",
            StartDate = DateTime.Today.AddDays(40).AddHours(9), EndDate = DateTime.Today.AddDays(41).AddHours(18), Capacity = 100,
            RegistrationDeadline = DateTime.Today.AddDays(35), Status = EventStatus.Draft });

        // seed: student registered in event 1, event 9 nearly full
        Seed(1, "u-stu", "Omar Student", "student@campus.edu");
        Seed(9, "x1", "Mona Ali", "mona@campus.edu"); Seed(9, "x2", "Kareem Adel", "kareem@campus.edu");
    }

    private void Seed(int ev, string uid, string name, string email) =>
        _regs.Add(new EventRegistration { Id = _nextReg++, EventId = ev, StudentId = uid, StudentName = name, StudentEmail = email });

    private Event Hydrate(Event e)
    {
        e.Category = _cats.FirstOrDefault(c => c.Id == e.CategoryId);
        e.ConfirmedCount = _regs.Count(r => r.EventId == e.Id && r.Status == RegistrationStatus.Confirmed);
        return e;
    }

    // ---------------- Events ----------------
    public PagedResult<Event> SearchEvents(string? search, int? categoryId, DateTime? from, bool availableOnly, int page, int pageSize)
    {
        lock (_lock)
        {
            var q = _events.Select(Hydrate).Where(e => e.Status == EventStatus.Published);
            if (!string.IsNullOrWhiteSpace(search)) q = q.Where(e => e.Title.Contains(search.Trim(), StringComparison.OrdinalIgnoreCase));
            if (categoryId.HasValue) q = q.Where(e => e.CategoryId == categoryId);
            if (from.HasValue) q = q.Where(e => e.StartDate.Date >= from.Value.Date);
            if (availableOnly) q = q.Where(e => e.SeatsLeft > 0);
            var list = q.OrderBy(e => e.StartDate).ToList();
            page = Math.Max(1, page);
            return new PagedResult<Event> { Items = list.Skip((page - 1) * pageSize).Take(pageSize).ToList(), Page = page, PageSize = pageSize, Total = list.Count };
        }
    }

    public List<Event> GetUpcoming(int take) { lock (_lock) return _events.Select(Hydrate).Where(e => e.Status == EventStatus.Published && e.StartDate >= DateTime.Now).OrderBy(e => e.StartDate).Take(take).ToList(); }
    public Event? GetEvent(int id) { lock (_lock) { var e = _events.FirstOrDefault(x => x.Id == id); return e == null ? null : Hydrate(e); } }
    public List<Category> GetCategories() { lock (_lock) return _cats.OrderBy(c => c.Name).ToList(); }

    // ---------------- Registration ----------------
    public (bool Ok, string Message) Register(int eventId, string studentId)
    {
        lock (_lock)
        {
            var e = _events.FirstOrDefault(x => x.Id == eventId);
            var u = _users.FirstOrDefault(x => x.Id == studentId);
            if (e == null || u == null) return (false, "Event not found.");
            Hydrate(e);
            if (e.Status == EventStatus.Cancelled) return (false, "This event has been cancelled.");
            if (e.Status != EventStatus.Published) return (false, "This event is not open for registration.");
            if (DateTime.Now > e.RegistrationDeadline) return (false, "The registration deadline has passed.");
            if (_regs.Any(r => r.EventId == eventId && r.StudentId == studentId && r.Status == RegistrationStatus.Confirmed)) return (false, "You are already registered for this event.");
            if (e.SeatsLeft <= 0) return (false, "Sorry, this event is full.");
            _regs.Add(new EventRegistration { Id = _nextReg++, EventId = eventId, StudentId = studentId, StudentName = u.FullName, StudentEmail = u.Email });
            return (true, "You are registered successfully!");
        }
    }

    public (bool Ok, string Message) CancelRegistration(int registrationId, string studentId)
    {
        lock (_lock)
        {
            var r = _regs.FirstOrDefault(x => x.Id == registrationId && x.StudentId == studentId);
            if (r == null) return (false, "Registration not found.");
            var e = _events.First(x => x.Id == r.EventId);
            if (r.Status == RegistrationStatus.Cancelled) return (false, "Already cancelled.");
            if (e.StartDate <= DateTime.Now) return (false, "You cannot cancel after the event has started.");
            r.Status = RegistrationStatus.Cancelled;
            return (true, "Your registration was cancelled.");
        }
    }

    public EventRegistration? GetRegistration(int eventId, string studentId)
    { lock (_lock) return _regs.FirstOrDefault(r => r.EventId == eventId && r.StudentId == studentId && r.Status == RegistrationStatus.Confirmed); }

    public List<EventRegistration> GetStudentRegistrations(string studentId)
    {
        lock (_lock)
        {
            var list = _regs.Where(r => r.StudentId == studentId).OrderByDescending(r => r.RegistrationDate).ToList();
            foreach (var r in list) r.Event = Hydrate(_events.First(e => e.Id == r.EventId));
            return list;
        }
    }

    // ---------------- Organizer ----------------
    public List<Event> GetOrganizerEvents(string userId, bool isAdmin)
    { lock (_lock) return _events.Where(e => isAdmin || e.OrganizerId == userId).Select(Hydrate).OrderByDescending(e => e.StartDate).ToList(); }

    public bool CanEdit(Event ev, string userId, bool isAdmin) => isAdmin || ev.OrganizerId == userId;

    public (bool Ok, string Message, int Id) SaveEvent(EventInput i, string organizerId, string organizerName, bool isAdmin)
    {
        lock (_lock)
        {
            Event? e;
            if (i.Id == 0)
            {
                e = new Event { Id = _nextEvent++, OrganizerId = organizerId, OrganizerName = organizerName, Status = EventStatus.Draft };
                _events.Add(e);
            }
            else
            {
                e = _events.FirstOrDefault(x => x.Id == i.Id);
                if (e == null) return (false, "Event not found.", 0);
                if (!CanEdit(e, organizerId, isAdmin)) return (false, "You are not allowed to edit this event.", 0);
                var confirmed = _regs.Count(r => r.EventId == e.Id && r.Status == RegistrationStatus.Confirmed);
                if (e.Status == EventStatus.Published && i.Capacity < confirmed)
                    return (false, $"Capacity cannot be lower than the current {confirmed} confirmed registrations.", e.Id);
            }
            e.Title = i.Title; e.Description = i.Description; e.Requirements = i.Requirements; e.CategoryId = i.CategoryId;
            e.Venue = i.Venue; e.StartDate = i.StartDate; e.EndDate = i.EndDate; e.Capacity = i.Capacity; e.RegistrationDeadline = i.RegistrationDeadline;
            return (true, "Event saved.", e.Id);
        }
    }

    public (bool Ok, string Message) SetEventStatus(int eventId, EventStatus status, string userId, bool isAdmin)
    {
        lock (_lock)
        {
            var e = _events.FirstOrDefault(x => x.Id == eventId);
            if (e == null) return (false, "Event not found.");
            if (!CanEdit(e, userId, isAdmin)) return (false, "You are not allowed to change this event.");
            e.Status = status;
            return (true, $"Event is now {status}.");
        }
    }

    public List<EventRegistration> GetEventRegistrations(int eventId)
    { lock (_lock) return _regs.Where(r => r.EventId == eventId && r.Status == RegistrationStatus.Confirmed).OrderBy(r => r.StudentName).ToList(); }

    public (bool Ok, string Message) MarkAttendance(int registrationId, AttendanceStatus status, string userId, bool isAdmin)
    {
        lock (_lock)
        {
            var r = _regs.FirstOrDefault(x => x.Id == registrationId && x.Status == RegistrationStatus.Confirmed);
            if (r == null) return (false, "Only registered participants can be marked.");
            var e = _events.First(x => x.Id == r.EventId);
            if (!CanEdit(e, userId, isAdmin)) return (false, "Not allowed.");
            r.Attendance = status;
            return (true, "Attendance saved.");
        }
    }

    // ---------------- Accounts ----------------
    public AppUser? ValidateLogin(string email, string password)
    { lock (_lock) return _users.FirstOrDefault(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase) && u.Password == password); }

    public (bool Ok, string Message, AppUser? User) RegisterStudent(RegisterInput i)
    {
        lock (_lock)
        {
            if (_users.Any(u => u.Email.Equals(i.Email, StringComparison.OrdinalIgnoreCase))) return (false, "This email is already registered.", null);
            var u = new AppUser { FullName = i.FullName, Email = i.Email, Phone = i.Phone, Password = i.Password, Role = Roles.Student };
            _users.Add(u);
            return (true, "Account created.", u);
        }
    }

    public AppUser? GetUser(string id) { lock (_lock) return _users.FirstOrDefault(u => u.Id == id); }

    public (bool Ok, string Message) UpdateProfile(string id, ProfileInput i)
    {
        lock (_lock)
        {
            var u = _users.FirstOrDefault(x => x.Id == id);
            if (u == null) return (false, "User not found.");
            u.FullName = i.FullName; u.Phone = i.Phone;
            return (true, "Profile updated.");
        }
    }

    // ---------------- Admin ----------------
    public List<AppUser> GetUsers() { lock (_lock) return _users.OrderBy(u => u.FullName).ToList(); }

    public (bool Ok, string Message) ChangeUserRole(string userId, string role)
    {
        lock (_lock)
        {
            var u = _users.FirstOrDefault(x => x.Id == userId);
            if (u == null || !new[] { Roles.Student, Roles.Organizer, Roles.Admin }.Contains(role)) return (false, "Invalid request.");
            u.Role = role; return (true, $"{u.FullName} is now {role}.");
        }
    }

    public (bool Ok, string Message) AddCategory(Category c)
    {
        lock (_lock)
        {
            if (_cats.Any(x => x.Name.Equals(c.Name, StringComparison.OrdinalIgnoreCase))) return (false, "Category already exists.");
            c.Id = _nextCat++; _cats.Add(c); return (true, "Category added.");
        }
    }

    public (bool Ok, string Message) DeleteCategory(int id)
    {
        lock (_lock)
        {
            if (_events.Any(e => e.CategoryId == id)) return (false, "Cannot delete: events use this category.");
            _cats.RemoveAll(c => c.Id == id); return (true, "Category deleted.");
        }
    }

    public ReportStats GetStats()
    {
        lock (_lock)
        {
            var stats = new ReportStats();
            stats.TotalEvents = _events.Count;
            stats.PublishedEvents = _events.Count(e => e.Status == EventStatus.Published);
            stats.TotalRegistrations = _regs.Count(r => r.Status == RegistrationStatus.Confirmed);
            stats.Attended = _regs.Count(r => r.Attendance == AttendanceStatus.Attended);
            stats.Absent = _regs.Count(r => r.Attendance == AttendanceStatus.Absent);
            stats.UsersCount = _users.Count;

            foreach (var e in _events)
            {
                Hydrate(e);
                var mine = _regs.Where(r => r.EventId == e.Id && r.Status == RegistrationStatus.Confirmed).ToList();
                stats.Rows.Add(new EventReportRow
                {
                    EventId = e.Id, Title = e.Title, StartDate = e.StartDate, Capacity = e.Capacity,
                    Registered = e.ConfirmedCount, SeatsLeft = e.SeatsLeft,
                    Attended = mine.Count(r => r.Attendance == AttendanceStatus.Attended),
                    Absent = mine.Count(r => r.Attendance == AttendanceStatus.Absent)
                });
                if (e.Status == EventStatus.Published) stats.TotalSeatsLeft += e.SeatsLeft;
            }
            stats.Rows = stats.Rows.OrderBy(r => r.StartDate).ToList();

            foreach (var c in _cats)
                stats.ByCategory.Add(new CategoryCount { Category = c.Name, Events = _events.Count(e => e.CategoryId == c.Id) });
            return stats;
        }
    }
}
