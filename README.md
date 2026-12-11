**Campus Events & Workshops Management System**

- How to run:

	1. Open `CampusEvents.csproj`
	2. Press **F5** (or **Ctrl+F5**).
	3. Default accounts:
	
		| Role | Email | Password|
		|---|---|---|
		| Student | student@campus.edu | Student@123 |
		| Organizer | org@campus.edu | Org@123 |
		| Administrator | admin@campus.edu | Admin@123 |

- Which pages each role can access:

	| URL | Who |
	|---|---|
	| `/Index`, `/Events/Index`, `/Events/Details/{id}` | Everyone |
	| `/Account/Login`, `/Account/Register`, `/Account/Profile` | Account |
	| `/Student/MyRegistrations` | Student |
	| `/Organizer/Events` (+ Create, Edit), `/Organizer/Attendance?eventId=` | Organizer / Admin |	
	| `/Admin/Users`, `/Admin/Categories`, `/Admin/Reports` (dashboard) | Admin |
