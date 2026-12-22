using CampusEvents.Data;
using Microsoft.EntityFrameworkCore;

namespace CampusEvents.Services;

public class EfEventService(AppDbContext db) : IEventService
{
    private const string Busy = "The event was changed by someone else at the same moment. Please try again.";

    private int Confirmed(int eventId) =>
        db.EventRegistrations.Count(r => r.EventId == eventId && r.Status == RegistrationStatus.Confirmed);

    private List<Event> WithCounts(List<Event> events)
    {
        var ids = events.Select(e => e.Id).ToList();
        var counts = db.EventRegistrations
            .Where(r => ids.Contains(r.EventId) && r.Status == RegistrationStatus.Confirmed)
            .GroupBy(r => r.EventId)
            .Select(g => new { g.Key, Count = g.Count() })
            .ToDictionary(x => x.Key, x => x.Count);
        foreach (var e in events) e.ConfirmedCount = counts.GetValueOrDefault(e.Id);
        return events;
    }

    private bool TrySave()
    {
        try { db.SaveChanges(); return true; }
        catch (DbUpdateException) { return false; }
    }

    public PagedResult<Event> SearchEvents(string? search, int? categoryId, DateTime? from, bool availableOnly, int page, int pageSize)
    {
        var q = db.Events.Include(e => e.Category)
    .Where(e => e.Status == EventStatus.Published && e.StartDate >= DateTime.Now);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            q = q.Where(e => e.Title.Contains(term));
        }
        if (categoryId.HasValue) q = q.Where(e => e.CategoryId == categoryId);
        if (from.HasValue) q = q.Where(e => e.StartDate >= from.Value.Date);
        if (availableOnly)
            q = q.Where(e => e.RegistrationDeadline >= DateTime.Now &&
                db.EventRegistrations.Count(r => r.EventId == e.Id && r.Status == RegistrationStatus.Confirmed) < e.Capacity);
        page = Math.Max(1, page);
        return new PagedResult<Event>
        {
            Page = page,
            PageSize = pageSize,
            Total = q.Count(),
            Items = WithCounts(q.OrderBy(e => e.StartDate).Skip((page - 1) * pageSize).Take(pageSize).ToList())
        };
    }

    public List<Event> GetUpcoming(int take) => WithCounts(db.Events.Include(e => e.Category)
        .Where(e => e.Status == EventStatus.Published && e.StartDate >= DateTime.Now)
        .OrderBy(e => e.StartDate).Take(take).ToList());

    public Event? GetEvent(int id)
    {
        var ev = db.Events.Include(e => e.Category).Include(e => e.Organizer).FirstOrDefault(e => e.Id == id);
        if (ev != null) ev.ConfirmedCount = Confirmed(id);
        return ev;
    }

    public List<Category> GetCategories() => db.Categories.OrderBy(c => c.Name).ToList();

    public (bool Ok, string Message) Register(int eventId, string studentId)
    {
        var ev = db.Events.Find(eventId);
        if (ev == null) return (false, "Event not found.");
        var existing = db.EventRegistrations.Include(r => r.Attendance).FirstOrDefault(r => r.EventId == eventId && r.StudentId == studentId);
        var error = EventRules.RegistrationError(ev, existing?.Status == RegistrationStatus.Confirmed, Confirmed(eventId));
        if (error != null) return (false, error);

        if (existing == null)
            db.EventRegistrations.Add(new EventRegistration { EventId = eventId, StudentId = studentId });
        else
        {
            existing.Status = RegistrationStatus.Confirmed;
            existing.RegistrationDate = DateTime.Now;
            if (existing.Attendance != null) db.Attendances.Remove(existing.Attendance);
        }
        db.Entry(ev).State = EntityState.Modified;
        return TrySave() ? (true, "You are registered successfully!") : (false, Busy);
    }

    public (bool Ok, string Message) CancelRegistration(int registrationId, string studentId)
    {
        var r = db.EventRegistrations.Include(x => x.Event).FirstOrDefault(x => x.Id == registrationId && x.StudentId == studentId);
        if (r == null) return (false, "Registration not found.");
        var error = EventRules.CancellationError(r, r.Event!);
        if (error != null) return (false, error);
        r.Status = RegistrationStatus.Cancelled;
        db.SaveChanges();
        return (true, "Your registration was cancelled.");
    }

    public EventRegistration? GetRegistration(int eventId, string studentId) =>
        db.EventRegistrations.FirstOrDefault(r => r.EventId == eventId && r.StudentId == studentId && r.Status == RegistrationStatus.Confirmed);

    public List<EventRegistration> GetStudentRegistrations(string studentId)
    {
        var list = db.EventRegistrations.Include(r => r.Event).Include(r => r.Attendance)
            .Where(r => r.StudentId == studentId).OrderByDescending(r => r.RegistrationDate).ToList();
        WithCounts(list.Select(r => r.Event!).ToList());
        return list;
    }

    public List<Event> GetOrganizerEvents(string userId, bool isAdmin) => WithCounts(db.Events.Include(e => e.Category)
        .Where(e => isAdmin || e.OrganizerId == userId).OrderByDescending(e => e.StartDate).ToList());

    public bool CanEdit(Event ev, string userId, bool isAdmin) => EventRules.CanManage(ev, userId, isAdmin);

    public (bool Ok, string Message, int Id) SaveEvent(EventInput i, string organizerId, string organizerName, bool isAdmin)
    {
        if (!db.Categories.Any(c => c.Id == i.CategoryId)) return (false, "Please choose a valid category.", i.Id);
        var ev = i.Id == 0 ? new Event { OrganizerId = organizerId } : db.Events.Find(i.Id);
        if (ev == null) return (false, "Event not found.", 0);
        if (i.Id == 0) db.Events.Add(ev);
        else
        {
            if (!CanEdit(ev, organizerId, isAdmin)) return (false, "You are not allowed to edit this event.", 0);
                        if (ev.Status == EventStatus.Cancelled) return (false, "A cancelled event cannot be edited.", ev.Id);
            var error = EventRules.CapacityError(ev, i.Capacity, Confirmed(ev.Id));
            if (error != null) return (false, error, ev.Id);
        }

        ev.Title = i.Title; ev.Description = i.Description; ev.Requirements = i.Requirements; ev.CategoryId = i.CategoryId;
        ev.Venue = i.Venue; ev.StartDate = i.StartDate; ev.EndDate = i.EndDate; ev.Capacity = i.Capacity; ev.RegistrationDeadline = i.RegistrationDeadline;
        return TrySave() ? (true, "Event saved.", ev.Id) : (false, Busy, ev.Id);
    }

    public (bool Ok, string Message) SetEventStatus(int eventId, EventStatus status, string userId, bool isAdmin)
    {
        var ev = db.Events.Find(eventId);
        if (ev == null) return (false, "Event not found.");
        if (!CanEdit(ev, userId, isAdmin)) return (false, "You are not allowed to change this event.");
        var error = EventRules.StatusError(ev, status, Confirmed(eventId));
        if (error != null) return (false, error);
        ev.Status = status;
        return TrySave() ? (true, $"Event is now {status}.") : (false, Busy);
    }

    public List<EventRegistration> GetEventRegistrations(int eventId) =>
        db.EventRegistrations.Include(r => r.Student).Include(r => r.Attendance)
            .Where(r => r.EventId == eventId && r.Status == RegistrationStatus.Confirmed)
            .OrderBy(r => r.Student!.FullName).ToList();

    public (bool Ok, string Message) MarkAttendance(int registrationId, AttendanceStatus status, string userId, bool isAdmin)
    {
        var r = db.EventRegistrations.Include(x => x.Event).Include(x => x.Attendance)
            .FirstOrDefault(x => x.Id == registrationId && x.Status == RegistrationStatus.Confirmed);
        if (r == null) return (false, "Only registered participants can be marked.");
        if (!CanEdit(r.Event!, userId, isAdmin)) return (false, "You are not allowed to record attendance for this event.");
        if (r.Event!.Status == EventStatus.Cancelled) return (false, "Attendance cannot be recorded for a cancelled event.");
        if (r.Event!.StartDate > DateTime.Now) return (false, "The event has not started yet.");

        r.Attendance ??= new Attendance();
        r.Attendance.AttendanceStatus = status;
        r.Attendance.RecordedAt = DateTime.Now;
        r.Attendance.RecordedBy = userId;
        db.SaveChanges();
        return (true, "Attendance saved.");
    }

    public (bool Ok, string Message) AddCategory(Category c)
    {
        var name = c.Name.Trim();
        if (db.Categories.Any(x => x.Name == name)) return (false, "Category already exists.");
        db.Categories.Add(new Category { Name = name, Description = c.Description });
        db.SaveChanges();
        return (true, "Category added.");
    }

    public (bool Ok, string Message) DeleteCategory(int id)
    {
        if (db.Events.Any(e => e.CategoryId == id)) return (false, "Cannot delete: events use this category.");
        var c = db.Categories.Find(id);
        if (c == null) return (false, "Category not found.");
        db.Categories.Remove(c);
        db.SaveChanges();
        return (true, "Category deleted.");
    }

    public ReportStats GetStats()
    {
        var events = WithCounts(db.Events.OrderBy(e => e.StartDate).ToList());
        var marks = db.Attendances.Where(a => a.EventRegistration!.Status == RegistrationStatus.Confirmed)
            .Select(a => new { a.EventRegistration!.EventId, a.AttendanceStatus }).ToList();
        int Marked(AttendanceStatus s, int? eventId = null) =>
            marks.Count(m => m.AttendanceStatus == s && (eventId == null || m.EventId == eventId));

        return new ReportStats
        {
            TotalEvents = events.Count,
            PublishedEvents = events.Count(e => e.Status == EventStatus.Published),
            TotalRegistrations = events.Sum(e => e.ConfirmedCount),
            TotalSeatsLeft = events.Where(e => e.Status == EventStatus.Published).Sum(e => e.SeatsLeft),
            Attended = Marked(AttendanceStatus.Attended),
            Absent = Marked(AttendanceStatus.Absent),
            UsersCount = db.Users.Count(),
            ByCategory = db.Categories.Select(c => new CategoryCount { Category = c.Name, Events = db.Events.Count(e => e.CategoryId == c.Id) }).ToList(),
            Rows = events.Select(e => new EventReportRow
            {
                EventId = e.Id, Title = e.Title, StartDate = e.StartDate, Capacity = e.Capacity,
                Registered = e.ConfirmedCount, SeatsLeft = e.SeatsLeft,
                Attended = Marked(AttendanceStatus.Attended, e.Id), Absent = Marked(AttendanceStatus.Absent, e.Id)
            }).ToList()
        };
    }
}
