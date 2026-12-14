using CampusEvents.Models;

namespace CampusEvents.Services;

public static class EventRules
{
    public static bool CanManage(Event e, string userId, bool isAdmin) => isAdmin || e.OrganizerId == userId;

    public static string? RegistrationError(Event e, bool alreadyRegistered, int confirmed)
    {
        if (e.Status == EventStatus.Cancelled) return "This event has been cancelled.";
        if (e.Status != EventStatus.Published) return "This event is not open for registration.";
        if (DateTime.Now > e.RegistrationDeadline) return "The registration deadline has passed.";
        if (alreadyRegistered) return "You are already registered for this event.";
        if (confirmed >= e.Capacity) return "Sorry, this event is full.";
        return null;
    }

    public static string? CancellationError(EventRegistration r, Event e)
    {
        if (r.Status == RegistrationStatus.Cancelled) return "Already cancelled.";
        if (e.StartDate <= DateTime.Now) return "You cannot cancel after the event has started.";
        return null;
    }

    public static string? CapacityError(Event e, int newCapacity, int confirmed) =>
        e.Status == EventStatus.Published && newCapacity < confirmed
            ? $"Capacity cannot be lower than the current {confirmed} confirmed registrations."
            : null;

    public static string? StatusError(Event e, EventStatus next, int confirmed)
    {
        if (e.Status == EventStatus.Cancelled) return "A cancelled event cannot be changed.";
        if (next == EventStatus.Draft && confirmed > 0) return "Students are already registered. Cancel the event instead.";
        return null;
    }
}
