# FITNEXUS - Gym Management System

FITNEXUS is a web-based Gym Management System built using ASP.NET Core MVC, Entity Framework Core, SQL Server, and ASP.NET Identity.

The system helps gyms manage members, trainers, memberships, sessions, attendance, bookings, body statistics, and calorie calculations through role-based dashboards.

---

## Demo Video

[Watch Project Demo](https://drive.google.com/file/d/1MyVBjendphky6iGs8BJyjOl3eKD97ncw/view?usp=drive_link)

---

## Screenshots

### Login Page
![Login Page](docs/screenshots/login-page.png)

### Members List
![Members List](docs/screenshots/members-list.png)

### Member Dashboard
![Member Dashboard](docs/screenshots/member-dashboard.png)

### Trainer Dashboard
![Trainer Dashboard](docs/screenshots/trainer-dashboard.png)

### Create Session
![Create Session](docs/screenshots/create-session.png)

### Session Details and Attendance
![Session Details and Attendance](docs/screenshots/session-details-attendance.png)

### Session Members Attendance
![Session Members Attendance](docs/screenshots/session-members-attendance.png)

### Attendance Page
![Attendance Page](docs/screenshots/attendance-page.png)

### TDEE Calculator
![TDEE Calculator](docs/screenshots/tdee-calculator.png)

### TDEE Calculator Result
![TDEE Calculator Result](docs/screenshots/tdee-calculator2.png)

### TDEE Calculator History
![TDEE Calculator History](docs/screenshots/tdee-calculator3.png)

---

## Technologies Used

- ASP.NET Core MVC
- C#
- Entity Framework Core
- SQL Server
- ASP.NET Identity
- LINQ
- Repository Pattern
- Unit of Work
- AutoMapper
- Bootstrap
- HTML
- CSS
- JavaScript

---

## Project Architecture

The project follows a layered architecture:

### Presentation Layer (PL)
Contains Controllers, Views, and UI logic.

### Business Logic Layer (BLL)
Contains Services, Interfaces, ViewModels, AutoMapper profiles, and business logic.

### Data Access Layer (DAL)
Contains Entities, DbContext, Entity Configurations, Migrations, Seed Data, Repositories, and Unit of Work.

---

## Main Features

- Role-based authentication and authorization.
- Admin dashboard.
- Trainer dashboard.
- Member dashboard.
- Member management.
- Trainer management.
- Membership and plan management.
- Session booking.
- Attendance tracking with check-in and check-out.
- Body statistics tracking.
- BMI, BMR, and TDEE calculation.
- Image upload for members and trainers.
- Repository Pattern and Unit of Work.
- Clean layered architecture.

---

## User Roles

### Admin / SuperAdmin
- Manage members.
- Manage trainers.
- Manage sessions.
- Manage memberships and plans.
- Track attendance.
- View dashboards and reports.

### Trainer
- View assigned sessions.
- View booked members.
- Check in and check out members.
- Track session attendance.

### Member
- View profile.
- View membership details.
- View bookings.
- View body statistics.

---

## Database

The system uses SQL Server with Entity Framework Core Code First approach.

Migrations are used to create and update the database schema.

Seed data is used to insert default roles, admin users, categories, and plans.

---

## Design Patterns

### Repository Pattern
Used to separate database operations from business logic.

### Unit of Work
Used to manage repositories and save database changes in one place.

### Dependency Injection
Used to inject services and repositories into controllers and classes.

---

## Demo Accounts

You can use the following demo accounts to test the system roles:

| Role | Email | Password |
|---|---|---|
| SuperAdmin | superadmin.demo@fitnexus.com | SuperAdmin@123 |
| Admin | admin.demo@fitnexus.com | Admin@123 |
| Trainer | trainer.demo@fitnexus.com | Trainer@123 |
| Member | member.demo@fitnexus.com | Member@123 |

---

## How to Run the Project

1. Clone the repository.
2. Open `GymManagementSystem.sln` in Visual Studio.
3. Update the connection string in `appsettings.json`.
4. Open Package Manager Console.
5. Run:

```bash
Update-Database
```

6. Run the project.
7. Login using one of the demo accounts listed above.





