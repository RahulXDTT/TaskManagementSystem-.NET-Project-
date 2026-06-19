# Task Management System (.NET MVC)

A beginner-friendly ASP.NET Core MVC project for managing tasks inside an organization.

This project lets users:
- register an account
- log in
- create tasks
- view all tasks
- edit tasks
- delete tasks
- search tasks by title

---

## 1. What You Are Building

This is a **Task Management System** for XYZ Corporation with a clean multi-layer design:
- **Presentation Layer** (MVC Controllers + Views)
- **Service Layer** (business orchestration)
- **Data Access Layer** (Entity Framework Core + SQL Server)

The app starts from the login page and uses session-based access control for task operations.

---

## 2. Architecture Overview

```mermaid
flowchart LR
    U[User in Browser]
    V[Views<br/>Razor .cshtml]
    C[Controllers<br/>UserController / TaskController]
    S[Service Layer<br/>ITMSService / TMSService]
    R[Repository Layer<br/>ITMSRepository / TMSRepository]
    D[(SQL Server LocalDB<br/>TMSDb)]
    EF[TaskDbContext<br/>Entity Framework Core]

    U --> V
    V --> C
    C --> S
    S --> R
    R --> EF
    EF --> D
```

### Request lifecycle (example: Create Task)

```mermaid
sequenceDiagram
    actor User
    participant View as Create.cshtml
    participant Controller as TaskController
    participant Service as TMSService
    participant Repo as TMSRepository
    participant Db as TaskDbContext/SQL Server

    User->>View: Fill form and submit
    View->>Controller: POST /Task/Create
    Controller->>Controller: Validate ModelState
    Controller->>Service: AddTask(task)
    Service->>Repo: AddTask(task)
    Repo->>Db: SaveChanges()
    Db-->>Repo: success
    Repo-->>Service: true
    Service-->>Controller: true
    Controller-->>User: Redirect to Task Index
```

---

## 3. Project Structure

```text
TaskManagementSystem/
├── Controllers/
│   ├── UserController.cs
│   └── TaskController.cs
├── DataAccessLayer/
│   ├── Data/
│   │   └── TaskDbContext.cs
│   ├── Models/
│   │   ├── User.cs
│   │   └── TaskInfo.cs
│   └── Repository/
│       ├── ITMSRepository.cs
│       └── TMSRepository.cs
├── ServiceLayer/
│   ├── ITMSService.cs
│   └── TMSService.cs
├── Models/
│   ├── UserDetails.cs
│   └── TaskDetails.cs
├── Views/
│   ├── User/
│   └── Task/
└── Program.cs
```

---

## 4. Database Design

```mermaid
erDiagram
    USERS ||--o{ TASKS : "assigned to"
    USERS {
        int UserId PK
        string Username
        string Password
        string Email
    }
    TASKS {
        int TaskId PK
        string Title
        string Description
        datetime DueDate
        string Status
        int AssignedUserId FK
    }
```

---

## 5. Validation Rules (Important)

### UserDetails (MVC Model)
- `UserId` is key
- `Username` required, max 35
- `Password` required, length 8 to 20
- `Email` required, valid email format, max 50

### TaskDetails (MVC Model)
- `TaskId` is key
- required: `Title`, `Description`, `DueDate`, `Status`, `AssignedUserId`
- `Title` length: 4 to 20
- `Description` length: less than 100
- `Status` options used in UI: `Started`, `InProgress`, `Completed`

---

## 6. Features and Endpoints

### UserController
- `GET /User/RegisterUser`
- `POST /User/RegisterUser`
- `GET /User/UpdatePassword`
- `POST /User/UpdatePassword`
- `GET /User/Login`
- `POST /User/Login`
- `GET /User/Logout`

### TaskController
- `GET /Task/Index`
- `GET /Task/Create`
- `POST /Task/Create`
- `GET /Task/Edit?taskId={id}`
- `POST /Task/Edit`
- `GET /Task/Delete?taskId={id}`
- `POST /Task/DeleteTask`
- `GET /Task/SearchTask`
- `POST /Task/SearchTask`

---

## 7. Prerequisites

Install these before running:
1. **.NET SDK 10.0+**
2. **SQL Server LocalDB** (or SQL Server instance)
3. (Optional) **Visual Studio / VS Code**

---

## 8. How to Run (Step by Step)

From project folder:

```powershell
cd F:\PROJECTS\.NET\TaskManagementSystem
dotnet restore
dotnet build
```

### Apply database migration

If `dotnet ef` is not installed globally, use the local tool manifest already in this project:

```powershell
dotnet tool restore
dotnet tool run dotnet-ef database update
```

### Run the app

```powershell
dotnet run
```

Then open the URL shown in terminal (example: `http://localhost:5182`).

---

## 9. Beginner Demo Flow

1. Open app (default route goes to `User/Login`)
2. Click **Register** and create a user
3. Log in with that user
4. Click **Add Task**, fill all fields, and create task
5. Go back to list and use **Edit**
6. Try **Search Task** by title
7. Use **Delete** to remove task
8. Click **Logout**

---

## 10. Configuration Notes

- Connection string is currently configured in:
  - `DataAccessLayer/Data/TaskDbContext.cs`
- Default DB:
  - `Server=(localdb)\mssqllocaldb;Database=TMSDb;...`
- Session is enabled in `Program.cs` with 30-minute timeout.

---

## 11. Tech Stack

- ASP.NET Core MVC
- Entity Framework Core
- SQL Server / LocalDB
- Razor Views
- Bootstrap (for UI styling)

---

## 12. Current Limitations (Good Learning Next Steps)

- Passwords are stored as plain text (for learning/demo only)
- No role-based authorization yet
- No automated tests yet
- Search currently finds exact title match

---

## 13. Suggested Improvements

If you want to continue this project:
1. Hash passwords with ASP.NET Identity or BCrypt
2. Add unit/integration tests
3. Add pagination and sorting in Task list
4. Add status filters and partial title search
5. Move connection string to `appsettings.json`

---

## 14. Troubleshooting

### Error: `ERR_CONNECTION_REFUSED`
- App is not running, or port changed.
- Re-run `dotnet run` and use the exact URL printed in terminal.

### Error: Migration/DB update fails
- Ensure LocalDB is installed.
- Run:

```powershell
dotnet tool restore
dotnet tool run dotnet-ef database update
```

### Login fails
- Register a user first.
- Check username/password carefully.

---

## 15. Learning Summary

This project is a good beginner example of how enterprise apps separate responsibilities:
- UI logic in controllers/views
- business flow in service layer
- data operations in repository + EF Core

That separation keeps code maintainable and easier to extend.
