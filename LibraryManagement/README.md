# Library Management System

An **ASP.NET Core MVC + Entity Framework Core** application for managing **books, authors, branches, customers, and loans** in a small library system.

---

## Prerequisites / Dependencies

Before running the application, ensure you have:

### Required
- **.NET 8 SDK** (or the version your project targets)
- **SQLite** (default) or **SQL Server** if switching providers
- **PowerShell** (for running `migrate.ps1`)

### Third-party integrations
- **Google OAuth** credentials  
- **Twitter/X OAuth** credentials  

These are stored via **dotnet user-secrets**.

---

## How to Run the Application

### 1. Restore dependencies
```bash
dotnet restore
```

### 2. Build the project
```bash
dotnet build
```

### 3. Configure your database
Update `appsettings.json`:
```json
"ConnectionStrings": {
  "DefaultConnection": "Data Source=library.db"
}
```

You may switch providers (e.g., SQL Server) in `Program.cs`.

---

## Authentication & Authorization

All pages require authentication.

Features include:

- Custom-styled **Register**, **Login**, and **Profile Management** pages  
- OAuth Providers:
  - Google  
  - Twitter (X)

Set credentials using Secret Manager:
```bash
dotnet user-secrets set "Authentication:Google:ClientId" "<id>"
dotnet user-secrets set "Authentication:Google:ClientSecret" "<secret>"

dotnet user-secrets set "Authentication:X:ClientId" "<id>"
dotnet user-secrets set "Authentication:X:ClientSecret" "<secret>"
```

---

## Error Handling & Debugging

- Centralized exception handling middleware  
- Custom **401** and **404** pages  
- Dedicated testing links in the navigation bar to intentionally trigger these errors  
- `Error.cshtml` is the fallback for all other exceptions  
- Category listing intentionally throws an exception for testing global error handling logic  

---

## Database Migration

Run helper script **`migrate.ps1`**:

```powershell
./migrate.ps1 InitialCreate
```

This creates or updates the SQLite/SQL Server database and applies all EF Core migrations.

---

## Automatic Seed Data

On startup, `DataSeeder.cs` inserts initial test data:

- 5 Categories (Sci-Fi, Fantasy, History, Biography, Mystery)
- 8 Authors
- 4 Library Branches
- 10 Customers
- 20 Books
- 10 Loans

No manual setup required — just run the app.

---

## Start the Application

```bash
dotnet run
```

Visit:
```
http://localhost:5142/
```

---

## Running Tests

This solution includes two test projects:

- **LibraryManagement.UnitTests**
- **LibraryManagement.IntegrationTests**

You can run all tests from the solution root, or target a specific test project.

### Run all tests
```bash
dotnet test
```

### Run only Unit Tests
```bash
dotnet test ./LibraryManagement.UnitTests
```

### Run only Integration Tests
```bash
dotnet test ./LibraryManagement.IntegrationTests
```

## Website Navigation

Use the top navigation bar to explore:

| Section | Description |
|--------|-------------|
| **Home** | Dashboard overview |
| **Books** | View, add, edit, delete |
| **Authors** | Manage authors |
| **Categories** | CRUD for categories |
| **Branches** | Library branches & inventory |
| **Customers** | Manage library members |
| **Loans** | Issue, renew, or return books |

---

**That’s it!**  
Run the app, execute the tests, and your seeded Library Management System will be live at `http://localhost:5142/`.
