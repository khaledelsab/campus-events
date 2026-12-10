# Campus Events & Workshops Management System - Frontend

ASP.NET Core Razor Pages (.NET 8) + Bootstrap 5. **Frontend is complete and runs with demo data** (no database needed yet).

## Run (Visual Studio 2022)
1. Open `CampusEvents.csproj` (File > Open > Project/Solution).
2. Press **F5** (or Ctrl+F5).
3. Demo logins:
   | Role | Email | Password |
   |---|---|---|
   | Student | student@campus.edu | Student@123 |
   | Organizer | org@campus.edu | Org@123 |
   | Administrator | admin@campus.edu | Admin@123 |

> If your lab uses another .NET version, change `<TargetFramework>` in the .csproj (e.g. net6.0 / net7.0).

Frontend work is split in two guides: `Docs/Member1_Public_and_Accounts.md` and `Docs/Member2_Organizer_and_Admin.md`.

## Pages (all done)
| URL | Who |
|---|---|
| `/Index`, `/Events/Index`, `/Events/Details/{id}` | Everyone |
| `/Account/Login`, `/Account/Register`, `/Account/Profile` | Account |
| `/Student/MyRegistrations` | Student |
| `/Organizer/Events` (+ Create, Edit), `/Organizer/Attendance?eventId=` | Organizer / Admin |
| `/Admin/Users`, `/Admin/Categories`, `/Admin/Reports` (dashboard - bonus) | Admin |

---
# HANDOFF FOR BACKEND / DATABASE TEAM

**The only thing to replace is the service.** Every page talks to `IEventService` (`Services/IEventService.cs`).
`Services/FakeEventService.cs` is an in-memory fake. 

### Steps
1. **NuGet**: `Microsoft.EntityFrameworkCore.SqlServer`, `Microsoft.EntityFrameworkCore.Tools`, `Microsoft.AspNetCore.Identity.EntityFrameworkCore`.
2. **Entities** (see `Models/Models.cs` and the project spec): `Category`, `Event`, `EventRegistration`, `Attendance` (new table: Id, EventRegistrationId, AttendanceStatus, RecordedAt, RecordedBy), and `ApplicationUser : IdentityUser`.
   - `Event.ConfirmedCount / SeatsLeft / IsRegistrationOpen` are `[NotMapped]` helpers - fill `ConfirmedCount` from confirmed registrations.
   - Move `EventRegistration.Attendance` into the separate `Attendance` table (currently a column in the fake).
3. **DbContext** + connection string (`appsettings.json` already has `DefaultConnection`), then in Package Manager Console: `Add-Migration InitialCreate` and `Update-Database` (Lab 9).
4. **Constraints**: PK/FK, `[Required]`, **unique index on (EventId, StudentId)** in `EventRegistration`.
5. **Create `EfEventService : IEventService`** and in `Program.cs` change
   `AddSingleton<IEventService, FakeEventService>()` to `AddScoped<IEventService, EfEventService>()`. Delete `FakeEventService.cs`.
6. **Identity**: replace cookie auth in `Program.cs` + `ValidateLogin / RegisterStudent / GetUser / UpdateProfile` + `LoginModel.SignInUser`. Keep role names: `Student`, `Organizer`, `Administrator` (the layout and `[Authorize]` folders rely on them). Seed the roles and the 3 demo users.
7. **Business rules to enforce in the service** (already shown in the fake):
   - Register: must be Published, not cancelled, before deadline, not already registered, seats left.
   - **Last seat**: use a transaction / `Serializable` isolation (or a concurrency token) so capacity is never exceeded.
   - Cancel registration only before event start. Capacity cannot go below confirmed count for a published event.
   - Only the owner or an Admin can edit an event / record attendance; attendance only for registered participants.
8. **Pagination**: `SearchEvents` must apply `Skip/Take` in the SQL query (not in memory).
9. **Seed data**: copy categories/events from the fake constructor.
10. Write the ER diagram + final README sections (deliverables in the spec).

Authorization by folder is already configured in `Program.cs` (`/Student`, `/Organizer`, `/Admin`).
